using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private Canvas canvas;
    private readonly Dictionary<string, GameObject> panels = new Dictionary<string, GameObject>();

    private TMP_Text scoreText;
    private TMP_Text coinsText;
    private TMP_Text comboText;
    private TMP_Text speedText;
    private TMP_Text toastText;
    private Coroutine toastRoutine;
    private Coroutine panelPopRoutine;

    private TMP_Text gameOverSummaryText;
    private TMP_Text gameOverReasonText;

    private bool uiBuilt;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        BuildUiIfNeeded();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHudChanged += RefreshHud;
            GameManager.Instance.OnStateChanged += OnGameStateChanged;
        }

        RefreshHud();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHudChanged -= RefreshHud;
            GameManager.Instance.OnStateChanged -= OnGameStateChanged;
        }
    }

    public void ShowMainMenu()
    {
        BuildUiIfNeeded();
        ShowOnly("MainMenu");
    }

    public void ShowHud()
    {
        BuildUiIfNeeded();
        ShowOnly("HUD");
    }

    public void ShowPauseMenu()
    {
        BuildUiIfNeeded();
        ShowOnly("Pause");
    }

    public void ShowGameOver(string reason)
    {
        BuildUiIfNeeded();
        ShowOnly("GameOver");

        if (gameOverReasonText != null)
        {
            gameOverReasonText.text = string.IsNullOrWhiteSpace(reason) ? "Try Again!" : reason;
        }

        if (gameOverSummaryText != null && GameManager.Instance != null)
        {
            gameOverSummaryText.text = $"Score: {GameManager.Instance.Score}\nHigh Score: {GameManager.Instance.HighScore}\nCoins: {GameManager.Instance.Coins}";
        }
    }

    public void ShowRewardsPopup()
    {
        BuildUiIfNeeded();
        ShowOnly("Rewards");
    }

    public void ShowSettings()
    {
        BuildUiIfNeeded();
        ShowOnly("Settings");
    }

    public void ShowSkins()
    {
        BuildUiIfNeeded();
        ShowOnly("Skins");
    }

    public void ShowDailyRewardPopup()
    {
        BuildUiIfNeeded();
        ShowOnly("DailyReward");
    }

    public void ShowToast(string message)
    {
        BuildUiIfNeeded();
        if (toastText == null)
        {
            return;
        }

        if (toastRoutine != null)
        {
            StopCoroutine(toastRoutine);
        }

        toastRoutine = StartCoroutine(ToastRoutine(message));
    }

    public void PlayCoinPopup(string text)
    {
        ShowToast(text);
    }

    private IEnumerator ToastRoutine(string message)
    {
        toastText.gameObject.SetActive(true);
        toastText.text = message;
        toastText.alpha = 1f;

        float t = 0f;
        while (t < 0.9f)
        {
            t += Time.unscaledDeltaTime;
            toastText.alpha = Mathf.Lerp(1f, 0f, t / 0.9f);
            yield return null;
        }

        toastText.gameObject.SetActive(false);
    }

    private void OnGameStateChanged(GameManager.RunnerState state)
    {
        if (state == GameManager.RunnerState.Playing)
        {
            ShowHud();
        }
        else if (state == GameManager.RunnerState.MainMenu)
        {
            ShowMainMenu();
        }
    }

    private void BuildUiIfNeeded()
    {
        if (uiBuilt)
        {
            return;
        }

        EnsureEventSystem();

        GameObject canvasObj = new GameObject("RunnerCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        BuildMainMenu();
        BuildHud();
        BuildPauseMenu();
        BuildGameOver();
        BuildRewards();
        BuildSettings();
        BuildSkins();
        BuildDailyRewards();
        BuildToast();

        ShowMainMenu();
        uiBuilt = true;
    }

    private void BuildMainMenu()
    {
        GameObject panel = CreatePanel("MainMenu", new Color(0.05f, 0.1f, 0.2f, 0.82f));

        CreateText(panel.transform, "Mobile Runner", 96, new Vector2(0.5f, 0.78f), FontStyles.Bold, new Color(1f, 0.93f, 0.35f));
        CreateText(panel.transform, "Fast 2.5D Endless Fun", 44, new Vector2(0.5f, 0.72f), FontStyles.Normal, Color.white);

        CreateButton(panel.transform, "Play", new Vector2(0.5f, 0.57f), new Vector2(420, 140), new Color(0.15f, 0.75f, 0.3f), () => GameManager.Instance?.StartGame());
        CreateButton(panel.transform, "Skins", new Vector2(0.5f, 0.46f), new Vector2(420, 120), new Color(0.25f, 0.6f, 0.95f), ShowSkins);
        CreateButton(panel.transform, "Rewards", new Vector2(0.5f, 0.36f), new Vector2(420, 120), new Color(0.95f, 0.58f, 0.2f), ShowRewardsPopup);
        CreateButton(panel.transform, "Daily Reward", new Vector2(0.5f, 0.27f), new Vector2(420, 120), new Color(0.9f, 0.45f, 0.2f), ShowDailyRewardPopup);
        CreateButton(panel.transform, "Settings", new Vector2(0.5f, 0.18f), new Vector2(420, 120), new Color(0.62f, 0.4f, 0.95f), ShowSettings);
    }

    private void BuildHud()
    {
        GameObject panel = CreatePanel("HUD", new Color(0f, 0f, 0f, 0f));

        GameObject topBar = new GameObject("TopBar");
        topBar.transform.SetParent(panel.transform, false);
        RectTransform topRect = topBar.AddComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0f, 0.9f);
        topRect.anchorMax = new Vector2(1f, 1f);
        topRect.offsetMin = new Vector2(24, -10);
        topRect.offsetMax = new Vector2(-24, -24);

        Image topBg = topBar.AddComponent<Image>();
        topBg.color = new Color(0.07f, 0.09f, 0.16f, 0.72f);

        scoreText = CreateText(topBar.transform, "Score: 0", 48, new Vector2(0.15f, 0.5f), FontStyles.Bold, Color.white);
        coinsText = CreateText(topBar.transform, "Coins: 0", 40, new Vector2(0.45f, 0.5f), FontStyles.Bold, new Color(1f, 0.9f, 0.25f));
        comboText = CreateText(topBar.transform, "Combo x1", 40, new Vector2(0.68f, 0.5f), FontStyles.Bold, new Color(0.35f, 0.95f, 1f));
        speedText = CreateText(topBar.transform, "Speed 0", 36, new Vector2(0.86f, 0.5f), FontStyles.Bold, new Color(0.6f, 1f, 0.6f));

        CreateButton(panel.transform, "Pause", new Vector2(0.9f, 0.12f), new Vector2(220, 100), new Color(0.92f, 0.45f, 0.32f), () => GameManager.Instance?.PauseGame());
    }

    private void BuildPauseMenu()
    {
        GameObject panel = CreatePanel("Pause", new Color(0f, 0f, 0f, 0.6f));

        CreateText(panel.transform, "Paused", 90, new Vector2(0.5f, 0.7f), FontStyles.Bold, Color.white);
        CreateButton(panel.transform, "Resume", new Vector2(0.5f, 0.55f), new Vector2(400, 120), new Color(0.15f, 0.75f, 0.3f), () => GameManager.Instance?.ResumeGame());
        CreateButton(panel.transform, "Restart", new Vector2(0.5f, 0.44f), new Vector2(400, 120), new Color(0.95f, 0.6f, 0.2f), () => GameManager.Instance?.RestartRun());
        CreateButton(panel.transform, "Main Menu", new Vector2(0.5f, 0.33f), new Vector2(400, 120), new Color(0.42f, 0.52f, 0.96f), () => GameManager.Instance?.BackToMenu());
    }

    private void BuildGameOver()
    {
        GameObject panel = CreatePanel("GameOver", new Color(0f, 0f, 0f, 0.7f));

        CreateText(panel.transform, "Game Over", 100, new Vector2(0.5f, 0.76f), FontStyles.Bold, new Color(1f, 0.38f, 0.38f));
        gameOverReasonText = CreateText(panel.transform, "", 44, new Vector2(0.5f, 0.67f), FontStyles.Bold, Color.white);
        gameOverSummaryText = CreateText(panel.transform, "", 42, new Vector2(0.5f, 0.53f), FontStyles.Normal, new Color(0.93f, 0.95f, 1f));

        CreateButton(panel.transform, "Restart", new Vector2(0.5f, 0.36f), new Vector2(420, 120), new Color(0.2f, 0.78f, 0.35f), () => GameManager.Instance?.RestartRun());
        CreateButton(panel.transform, "Revive", new Vector2(0.5f, 0.25f), new Vector2(420, 120), new Color(0.95f, 0.7f, 0.2f), () => GameManager.Instance?.TryReviveWithRewardedAd());
        CreateButton(panel.transform, "Main Menu", new Vector2(0.5f, 0.14f), new Vector2(420, 120), new Color(0.44f, 0.56f, 0.95f), () => GameManager.Instance?.BackToMenu());
    }

    private void BuildRewards()
    {
        GameObject panel = CreatePanel("Rewards", new Color(0.04f, 0.09f, 0.14f, 0.92f));
        CreateText(panel.transform, "Rewards", 78, new Vector2(0.5f, 0.72f), FontStyles.Bold, new Color(1f, 0.9f, 0.2f));

        CreateButton(panel.transform, "Claim Daily", new Vector2(0.5f, 0.54f), new Vector2(420, 120), new Color(0.2f, 0.75f, 0.35f), () => GameManager.Instance?.ClaimDailyReward());
        CreateButton(panel.transform, "Double Reward (Ad)", new Vector2(0.5f, 0.43f), new Vector2(460, 120), new Color(0.95f, 0.6f, 0.2f), () =>
        {
            AdManager.Instance?.ShowRewarded("double_reward", success =>
            {
                if (success)
                {
                    SaveManager.Instance.AddSoftCoins(20);
                    ShowToast("Double Reward +20");
                }
            });
        });
        CreateButton(panel.transform, "Close", new Vector2(0.5f, 0.28f), new Vector2(320, 100), new Color(0.45f, 0.56f, 0.95f), ShowMainMenu);
    }

    private void BuildSettings()
    {
        GameObject panel = CreatePanel("Settings", new Color(0.08f, 0.08f, 0.14f, 0.93f));

        CreateText(panel.transform, "Settings", 78, new Vector2(0.5f, 0.72f), FontStyles.Bold, Color.white);
        CreateText(panel.transform, "Audio / Vibration hooks are ready", 38, new Vector2(0.5f, 0.55f), FontStyles.Normal, new Color(0.85f, 0.9f, 1f));
        CreateButton(panel.transform, "Back", new Vector2(0.5f, 0.3f), new Vector2(320, 100), new Color(0.45f, 0.56f, 0.95f), ShowMainMenu);
    }

    private void BuildSkins()
    {
        GameObject panel = CreatePanel("Skins", new Color(0.07f, 0.1f, 0.16f, 0.94f));

        CreateText(panel.transform, "Choose Skin", 78, new Vector2(0.5f, 0.76f), FontStyles.Bold, Color.white);

        for (int i = 0; i < 5; i++)
        {
            int index = i;
            float x = 0.2f + i * 0.15f;
            CreateButton(panel.transform, $"Skin {i + 1}", new Vector2(x, 0.52f), new Vector2(150, 110), SkinManager.Instance.GetSkinColor(i), () =>
            {
                SkinManager.Instance.TrySelectSkin(index);
                PlayerController player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                {
                    SkinManager.Instance.ApplySelectedSkin(player);
                }
            });
        }

        CreateButton(panel.transform, "Back", new Vector2(0.5f, 0.24f), new Vector2(320, 100), new Color(0.45f, 0.56f, 0.95f), ShowMainMenu);
    }

    private void BuildDailyRewards()
    {
        GameObject panel = CreatePanel("DailyReward", new Color(0.12f, 0.08f, 0.04f, 0.93f));

        CreateText(panel.transform, "Daily Reward", 78, new Vector2(0.5f, 0.74f), FontStyles.Bold, new Color(1f, 0.87f, 0.25f));
        CreateText(panel.transform, "Claim coins every day", 42, new Vector2(0.5f, 0.62f), FontStyles.Normal, Color.white);

        CreateButton(panel.transform, "Claim", new Vector2(0.5f, 0.46f), new Vector2(380, 120), new Color(0.22f, 0.77f, 0.3f), () => GameManager.Instance?.ClaimDailyReward());
        CreateButton(panel.transform, "Back", new Vector2(0.5f, 0.31f), new Vector2(320, 100), new Color(0.45f, 0.56f, 0.95f), ShowMainMenu);
    }

    private void BuildToast()
    {
        GameObject toastGo = new GameObject("ToastText");
        toastGo.transform.SetParent(canvas.transform, false);

        toastText = toastGo.AddComponent<TextMeshProUGUI>();
        toastText.fontSize = 62;
        toastText.fontStyle = FontStyles.Bold;
        toastText.alignment = TextAlignmentOptions.Center;
        toastText.color = new Color(1f, 0.94f, 0.24f);

        RectTransform rt = toastGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.84f);
        rt.anchorMax = new Vector2(0.5f, 0.84f);
        rt.sizeDelta = new Vector2(760, 120);
        rt.anchoredPosition = Vector2.zero;

        toastGo.SetActive(false);
    }

    private void RefreshHud()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (scoreText != null)
        {
            scoreText.text = $"Score: {GameManager.Instance.Score}";
        }
        if (coinsText != null)
        {
            coinsText.text = $"Coins: {GameManager.Instance.Coins}";
        }
        if (comboText != null)
        {
            comboText.text = $"Combo x{GameManager.Instance.ComboMultiplier}";
        }
        if (speedText != null)
        {
            speedText.text = $"Speed {GameManager.Instance.CurrentForwardSpeed:0.0}";
        }
    }

    private GameObject CreatePanel(string key, Color color)
    {
        GameObject panel = new GameObject(key);
        panel.transform.SetParent(canvas.transform, false);

        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image bg = panel.AddComponent<Image>();
        bg.color = color;

        panels[key] = panel;
        return panel;
    }

    private TMP_Text CreateText(Transform parent, string text, int size, Vector2 anchor, FontStyles style, Color color)
    {
        GameObject go = new GameObject($"Text_{text}");
        go.transform.SetParent(parent, false);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = new Vector2(920, 120);
        rt.anchoredPosition = Vector2.zero;

        return tmp;
    }

    private void CreateButton(Transform parent, string title, Vector2 anchor, Vector2 size, Color color, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonGo = new GameObject($"Button_{title}");
        buttonGo.transform.SetParent(parent, false);

        RectTransform rt = buttonGo.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = size;

        Image image = buttonGo.AddComponent<Image>();
        image.color = color;

        Button btn = buttonGo.AddComponent<Button>();
        btn.targetGraphic = image;
        btn.onClick.AddListener(() => AudioManager.Instance?.PlayUiClick());
        btn.onClick.AddListener(action);

        buttonGo.AddComponent<UIButtonBounce>();

        GameObject txt = new GameObject("Label");
        txt.transform.SetParent(buttonGo.transform, false);

        TextMeshProUGUI tmp = txt.AddComponent<TextMeshProUGUI>();
        tmp.text = title;
        tmp.fontSize = 44;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        RectTransform txrt = txt.GetComponent<RectTransform>();
        txrt.anchorMin = Vector2.zero;
        txrt.anchorMax = Vector2.one;
        txrt.offsetMin = Vector2.zero;
        txrt.offsetMax = Vector2.zero;
    }

    private void ShowOnly(string key)
    {
        foreach (KeyValuePair<string, GameObject> pair in panels)
        {
            bool active = pair.Key == key;
            if (pair.Value.activeSelf != active)
            {
                pair.Value.SetActive(active);
            }
        }

        if (panels.TryGetValue(key, out GameObject panel))
        {
            if (panelPopRoutine != null)
            {
                StopCoroutine(panelPopRoutine);
            }

            panelPopRoutine = StartCoroutine(PanelPopRoutine(panel.transform));
        }

        RefreshHud();
    }

    private IEnumerator PanelPopRoutine(Transform panel)
    {
        panel.localScale = new Vector3(0.96f, 0.96f, 1f);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 8f;
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 2f);
            float s = Mathf.Lerp(0.96f, 1f, eased);
            panel.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        panel.localScale = Vector3.one;
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }
}
