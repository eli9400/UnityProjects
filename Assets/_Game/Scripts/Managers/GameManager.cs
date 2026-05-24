using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    public enum RunnerState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    public static GameManager Instance { get; private set; }

    [Header("Runner Tuning")]
    [SerializeField] private float baseForwardSpeed = 9f;
    [SerializeField] private float maxForwardSpeed = 24f;
    [SerializeField] private float speedRampPerSecond = 0.22f;
    [SerializeField] private float scorePerMeter = 1.4f;
    [SerializeField] private float comboResetSeconds = 2f;

    public RunnerState State { get; private set; } = RunnerState.MainMenu;

    public bool IsGameplayRunning => State == RunnerState.Playing;
    public bool AcceptsGameplayInput => State == RunnerState.Playing;

    public int Score { get; private set; }
    public int Coins { get; private set; }
    public int ComboMultiplier { get; private set; } = 1;
    public float Distance { get; private set; }
    public float CurrentForwardSpeed { get; private set; }
    public int HighScore { get; private set; }
    public float Difficulty01 => Mathf.InverseLerp(baseForwardSpeed, maxForwardSpeed, CurrentForwardSpeed);

    public event Action OnHudChanged;
    public event Action<RunnerState> OnStateChanged;

    private int bonusScore;
    private float lastCoinTime = -999f;
    private float hudTick;
    private bool reviveUsed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        EnsureCoreManagers();
        EnsureSceneBootstrap();

        HighScore = SaveManager.Instance.GetHighScore();
        AnalyticsManager.Instance.LogEvent("session_awake");
    }

    private void Start()
    {
        Time.timeScale = 1f;
        ResetSessionValues();
        ChangeState(RunnerState.MainMenu);

        UIManager.Instance.ShowMainMenu();
        SpawnManager.Instance.ResetWorld();
    }

    private void Update()
    {
        if (State != RunnerState.Playing)
        {
            return;
        }

        CurrentForwardSpeed = Mathf.Min(maxForwardSpeed, CurrentForwardSpeed + speedRampPerSecond * Time.deltaTime);
        Distance += CurrentForwardSpeed * Time.deltaTime;

        int distanceScore = Mathf.FloorToInt(Distance * scorePerMeter);
        Score = distanceScore + bonusScore;

        MissionManager.Instance.ReportDistance(Distance);

        hudTick += Time.deltaTime;
        if (hudTick >= 0.06f)
        {
            hudTick = 0f;
            OnHudChanged?.Invoke();
        }

        if (ComboMultiplier > 1 && Time.time - lastCoinTime > comboResetSeconds)
        {
            ComboMultiplier = 1;
            OnHudChanged?.Invoke();
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        ResetSessionValues();
        MissionManager.Instance.ResetSession();

        SpawnManager.Instance.StartRun();
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.ForceRevive();
            SkinManager.Instance.ApplySelectedSkin(player);
        }

        ChangeState(RunnerState.Playing);
        UIManager.Instance.ShowHud();
        AnalyticsManager.Instance.LogEvent("run_start");
    }

    public void PauseGame()
    {
        if (State != RunnerState.Playing)
        {
            return;
        }

        Time.timeScale = 0f;
        ChangeState(RunnerState.Paused);
        UIManager.Instance.ShowPauseMenu();
        AudioManager.Instance.PlayUiClick();
    }

    public void ResumeGame()
    {
        if (State != RunnerState.Paused)
        {
            return;
        }

        Time.timeScale = 1f;
        ChangeState(RunnerState.Playing);
        UIManager.Instance.ShowHud();
        AudioManager.Instance.PlayUiClick();
    }

    public void TriggerGameOver(string reason)
    {
        if (State == RunnerState.GameOver)
        {
            return;
        }

        ChangeState(RunnerState.GameOver);
        Time.timeScale = 1f;

        AudioManager.Instance.PlayHit();
        UIManager.Instance.ShowGameOver(reason);
        CameraShake.ShakeOnce(0.25f, 0.22f);

        SaveResults();
        ProgressionManager.Instance.AddXp(Mathf.Max(10, Score / 4));
        MissionManager.Instance.ReportRunEnd(Score, Coins, Distance);

        AdManager.Instance.TryShowInterstitial("game_over");
        AnalyticsManager.Instance.LogEvent("game_over", ("reason", reason), ("score", Score.ToString()));
    }

    public void RestartRun()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        ChangeState(RunnerState.MainMenu);
        UIManager.Instance.ShowMainMenu();
        SpawnManager.Instance.ResetWorld();
    }

    public void AddScore(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        bonusScore += amount;
        Score += amount;
        OnHudChanged?.Invoke();
    }

    public void AddCoin(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Coins += amount;
        SaveManager.Instance.AddSoftCoins(amount);

        if (Time.time - lastCoinTime <= comboResetSeconds)
        {
            ComboMultiplier = Mathf.Min(9, ComboMultiplier + 1);
        }
        else
        {
            ComboMultiplier = 1;
        }

        lastCoinTime = Time.time;

        int comboScore = amount * 10 * ComboMultiplier;
        bonusScore += comboScore;
        Score += comboScore;

        MissionManager.Instance.ReportCoinCollect(amount);
        AnalyticsManager.Instance.LogEvent("coin_collect", ("combo", ComboMultiplier.ToString()));

        UIManager.Instance.PlayCoinPopup($"+{comboScore}");
        OnHudChanged?.Invoke();
    }

    public void TryReviveWithRewardedAd()
    {
        if (State != RunnerState.GameOver || reviveUsed)
        {
            return;
        }

        AdManager.Instance.ShowRewarded("revive", success =>
        {
            if (!success)
            {
                return;
            }

            reviveUsed = true;
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                player.ForceRevive();
            }

            SpawnManager.Instance.ClearImmediateDanger();
            ChangeState(RunnerState.Playing);
            UIManager.Instance.ShowHud();
            AnalyticsManager.Instance.LogEvent("revive_used");
        });
    }

    public void ClaimDailyReward()
    {
        if (!DailyRewardManager.Instance.TryClaimReward(out int rewardAmount, out int streak))
        {
            return;
        }

        SaveManager.Instance.AddSoftCoins(rewardAmount);
        UIManager.Instance.ShowToast($"Daily Reward +{rewardAmount} (Day {streak})");
        OnHudChanged?.Invoke();
        AnalyticsManager.Instance.LogEvent("daily_claim", ("amount", rewardAmount.ToString()));
    }

    private void SaveResults()
    {
        if (Score > HighScore)
        {
            HighScore = Score;
            SaveManager.Instance.SetHighScore(HighScore);
        }

        SaveManager.Instance.SetLastRunScore(Score);
        SaveManager.Instance.SetLastRunDistance(Distance);
        SaveManager.Instance.SetLastRunCoins(Coins);
    }

    private void ResetSessionValues()
    {
        Score = 0;
        Coins = 0;
        Distance = 0f;
        bonusScore = 0;
        CurrentForwardSpeed = baseForwardSpeed;
        ComboMultiplier = 1;
        lastCoinTime = -999f;
        reviveUsed = false;
        hudTick = 0f;

        OnHudChanged?.Invoke();
    }

    private void ChangeState(RunnerState nextState)
    {
        State = nextState;
        OnStateChanged?.Invoke(State);
    }

    private void EnsureCoreManagers()
    {
        EnsureManager<SaveManager>("SaveManager");
        EnsureManager<AudioManager>("AudioManager");
        EnsureManager<AnalyticsManager>("AnalyticsManager");
        EnsureManager<AdManager>("AdManager");
        EnsureManager<PoolManager>("PoolManager");
        EnsureManager<SpawnManager>("SpawnManager");
        EnsureManager<ProgressionManager>("ProgressionManager");
        EnsureManager<MissionManager>("MissionManager");
        EnsureManager<DailyRewardManager>("DailyRewardManager");
        EnsureManager<SkinManager>("SkinManager");
        EnsureManager<UIManager>("UIManager");
    }

    private void EnsureSceneBootstrap()
    {
        SceneBootstrapper.EnsureBaseScene();
    }

    private static void EnsureManager<T>(string objectName) where T : Component
    {
        if (FindFirstObjectByType<T>() != null)
        {
            return;
        }

        GameObject go = new GameObject(objectName);
        go.AddComponent<T>();
    }
}
