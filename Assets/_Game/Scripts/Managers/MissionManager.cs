using UnityEngine;

[DisallowMultipleComponent]
public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [SerializeField] private int coinMissionTarget = 20;
    [SerializeField] private float distanceMissionTarget = 220f;
    [SerializeField] private int scoreMissionTarget = 600;

    private int sessionCoins;
    private bool coinMissionDone;
    private bool distanceMissionDone;
    private bool scoreMissionDone;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ResetSession()
    {
        sessionCoins = 0;
        coinMissionDone = false;
        distanceMissionDone = false;
        scoreMissionDone = false;
    }

    public void ReportCoinCollect(int amount)
    {
        sessionCoins += amount;
        if (!coinMissionDone && sessionCoins >= coinMissionTarget)
        {
            coinMissionDone = true;
            GrantMissionReward("Coin Mission", 25, 40);
        }
    }

    public void ReportDistance(float distance)
    {
        if (!distanceMissionDone && distance >= distanceMissionTarget)
        {
            distanceMissionDone = true;
            GrantMissionReward("Distance Mission", 20, 35);
        }

        if (!scoreMissionDone && GameManager.Instance != null && GameManager.Instance.Score >= scoreMissionTarget)
        {
            scoreMissionDone = true;
            GrantMissionReward("Score Mission", 30, 45);
        }
    }

    public void ReportRunEnd(int score, int coins, float distance)
    {
        AnalyticsManager.Instance?.LogEvent("mission_run_end", ("score", score.ToString()), ("coins", coins.ToString()), ("distance", distance.ToString("0")));
    }

    private void GrantMissionReward(string missionName, int coins, int xp)
    {
        SaveManager.Instance.AddSoftCoins(coins);
        ProgressionManager.Instance.AddXp(xp);
        UIManager.Instance.ShowToast($"{missionName} +{coins} coins");
        AnalyticsManager.Instance?.LogEvent("mission_complete", ("name", missionName));
    }
}
