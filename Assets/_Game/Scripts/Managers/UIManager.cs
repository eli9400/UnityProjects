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
    private TMP_FontAsset runtimeFallbackFont;

    private bool uiBuilt;
    private bool isBuildingUi;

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
        if (uiBuilt || isBuildingUi)
        {
            return;
        }

        isBuildingUi = true;
        try
        {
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
            EnsureTmpFontReady();

            BuildMainMenu();
            BuildHud();
            BuildPauseMenu();
            BuildGameOver();
            BuildRewards();
            BuildSettings();
            BuildSkins();
            BuildDailyRewards();
            BuildToast();

            uiBuilt = true;
            ShowOnly("MainMenu");
        }
        finally
        {
            isBuildingUi = false;
        }
    }

    private void BuildMainMenu()
    {
        GameObject panel = CreatePanel("MainMenu", new Color(0.03f, 0.05f, 0.12f, 0.95f));
        CreateCard(panel.transform, "SoftGlowTop", new Vector2(0f, 0.74f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(0.1f, 0.2f, 0.45f, 0.2f), Color.clear);
        CreateCard(panel.transform, "SoftGlowBottom", new Vector2(0f, 0f), new Vector2(1f, 0.28f), Vector2.zero, Vector2.zero, new Color(0.2f, 0.08f, 0.32f, 0.14f), Color.clear);

        GameObject leftCard = CreateCard(
            panel.transform,
            "RunPreviewCard",
            new Vector2(0.04f, 0.08f),
            new Vector2(0.34f, 0.92f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.11f, 0.13f, 0.32f, 0.9f),
            new Color(0.25f, 0.95f, 1f, 0.45f));

        CreateText(leftCard.transform, "DEVICE TESTBED", 34, new Vector2(0.5f, 0.93f), new Vector2(520f, 90f), FontStyles.Bold, new Color(0.72f, 0.98f, 1f), TextAlignmentOptions.Center);

        GameObject phoneFrame = CreateCard(
            leftCard.transform,
            "PhoneFrame",
            new Vector2(0.08f, 0.38f),
            new Vector2(0.92f, 0.84f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.23f, 0.1f, 0.2f, 0.96f),
            new Color(1f, 0.45f, 0.65f, 0.45f));

        CreateText(phoneFrame.transform, "!", 84, new Vector2(0.5f, 0.64f), new Vector2(160f, 140f), FontStyles.Bold, new Color(1f, 0.82f, 0.3f), TextAlignmentOptions.Center);
        CreateText(phoneFrame.transform, "RUN READY", 48, new Vector2(0.5f, 0.48f), new Vector2(420f, 100f), FontStyles.Bold, new Color(1f, 0.75f, 0.62f), TextAlignmentOptions.Center);
        CreateText(phoneFrame.transform, "Tap START SESSION", 30, new Vector2(0.5f, 0.35f), new Vector2(420f, 80f), FontStyles.Normal, new Color(0.95f, 0.95f, 1f, 0.95f), TextAlignmentOptions.Center);

        GameObject stats = CreateCard(
            leftCard.transform,
            "QuickStats",
            new Vector2(0.08f, 0.26f),
            new Vector2(0.92f, 0.36f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.17f, 0.12f, 0.28f, 0.85f),
            new Color(0.65f, 0.74f, 1f, 0.35f));
        CreateText(stats.transform, "Coins + Combo + Distance", 26, new Vector2(0.5f, 0.62f), new Vector2(440f, 64f), FontStyles.Bold, new Color(1f, 0.92f, 0.42f), TextAlignmentOptions.Center);
        CreateText(stats.transform, "Everything updates live in HUD", 22, new Vector2(0.5f, 0.3f), new Vector2(440f, 56f), FontStyles.Normal, new Color(0.87f, 0.9f, 1f), TextAlignmentOptions.Center);

        CreateButton(leftCard.transform, "START SESSION", new Vector2(0.5f, 0.17f), new Vector2(430, 108), new Color(0.98f, 0.75f, 0.18f), () => GameManager.Instance?.StartGame());
        CreateButton(leftCard.transform, "SKIN GARAGE", new Vector2(0.5f, 0.09f), new Vector2(430, 92), new Color(0.35f, 0.8f, 1f), ShowSkins);

        GameObject rightCard = CreateCard(
            panel.transform,
            "ControlDeckCard",
            new Vector2(0.38f, 0.08f),
            new Vector2(0.96f, 0.92f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.07f, 0.1f, 0.2f, 0.92f),
            new Color(0.33f, 0.95f, 1f, 0.35f));

        CreateText(rightCard.transform, "SHOP & QUESTS", 54, new Vector2(0.16f, 0.93f), new Vector2(460f, 92f), FontStyles.Bold, new Color(0.37f, 0.98f, 1f), TextAlignmentOptions.Left);
        CreateText(rightCard.transform, "C# SCRIPTS", 34, new Vector2(0.55f, 0.93f), new Vector2(260f, 80f), FontStyles.Bold, new Color(0.85f, 0.9f, 1f, 0.8f), TextAlignmentOptions.Left);
        CreateText(rightCard.transform, "BRANDING HQ", 34, new Vector2(0.83f, 0.93f), new Vector2(260f, 80f), FontStyles.Bold, new Color(0.7f, 0.74f, 0.86f, 0.65f), TextAlignmentOptions.Left);

        GameObject readyCard = CreateCard(
            rightCard.transform,
            "ReadyCard",
            new Vector2(0.03f, 0.79f),
            new Vector2(0.97f, 0.88f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.1f, 0.13f, 0.26f, 0.9f),
            new Color(0.4f, 0.95f, 1f, 0.35f));
        CreateText(readyCard.transform, "Ready for Build", 30, new Vector2(0.12f, 0.5f), new Vector2(320f, 70f), FontStyles.Bold, new Color(0.76f, 1f, 0.95f), TextAlignmentOptions.Left);
        CreateButton(readyCard.transform, "REWARDS", new Vector2(0.83f, 0.5f), new Vector2(180, 66), new Color(0.98f, 0.66f, 0.2f), ShowRewardsPopup);

        CreateShopCard(rightCard.transform, new Vector2(0.03f, 0.56f), new Vector2(0.49f, 0.77f), "BOUNCY SLIME", "Standard jump speed", "EQUIPPED", new Color(0.76f, 0.6f, 1f), () => SkinManager.Instance.TrySelectSkin(0));
        CreateShopCard(rightCard.transform, new Vector2(0.51f, 0.56f), new Vector2(0.97f, 0.77f), "STAR KITTY", "Slide cooldown -10%", "UNLOCK", new Color(1f, 0.53f, 0.7f), ShowSkins);
        CreateShopCard(rightCard.transform, new Vector2(0.03f, 0.33f), new Vector2(0.49f, 0.54f), "BUBBLE PUPPY", "Jump boost +5%", "UNLOCK", new Color(0.42f, 0.95f, 1f), ShowSkins);
        CreateShopCard(rightCard.transform, new Vector2(0.51f, 0.33f), new Vector2(0.97f, 0.54f), "MECHA SLIME", "Coin multiplier +10%", "UNLOCK", new Color(0.43f, 1f, 0.65f), ShowSkins);

        GameObject questCard = CreateCard(
            rightCard.transform,
            "QuestCard",
            new Vector2(0.03f, 0.08f),
            new Vector2(0.97f, 0.28f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.11f, 0.14f, 0.24f, 0.93f),
            new Color(0.6f, 0.88f, 1f, 0.28f));
        CreateText(questCard.transform, "ACTIVE LEVEL QUESTS", 40, new Vector2(0.04f, 0.74f), new Vector2(520f, 70f), FontStyles.Bold, new Color(1f, 0.89f, 0.4f), TextAlignmentOptions.Left);
        CreateText(questCard.transform, "Amass stars in the runner and unlock skins.", 27, new Vector2(0.04f, 0.44f), new Vector2(760f, 62f), FontStyles.Normal, new Color(0.84f, 0.9f, 1f), TextAlignmentOptions.Left);
        CreateButton(questCard.transform, "DAILY REWARD", new Vector2(0.72f, 0.2f), new Vector2(210, 70), new Color(0.95f, 0.51f, 0.24f), ShowDailyRewardPopup);
        CreateButton(questCard.transform, "SETTINGS", new Vector2(0.9f, 0.2f), new Vector2(170, 70), new Color(0.43f, 0.57f, 0.97f), ShowSettings);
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

    private GameObject CreateCard(
        Transform parent,
        string name,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 offsetMin,
        Vector2 offsetMax,
        Color backgroundColor,
        Color borderColor)
    {
        GameObject card = new GameObject(name);
        card.transform.SetParent(parent, false);

        RectTransform rt = card.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        Image image = card.AddComponent<Image>();
        image.color = backgroundColor;

        if (borderColor.a > 0.01f)
        {
            Outline outline = card.AddComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(2f, -2f);

            Shadow shadow = card.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -5f);
        }

        return card;
    }

    private TMP_Text CreateText(Transform parent, string text, int size, Vector2 anchor, FontStyles style, Color color)
    {
        return CreateText(parent, text, size, anchor, new Vector2(920, 120), style, color, TextAlignmentOptions.Center);
    }

    private TMP_Text CreateText(
        Transform parent,
        string text,
        int size,
        Vector2 anchor,
        Vector2 sizeDelta,
        FontStyles style,
        Color color,
        TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject($"Text_{text}");
        go.transform.SetParent(parent, false);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset fontAsset = ResolveTmpFont();
        if (fontAsset != null)
        {
            tmp.font = fontAsset;
        }

        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = Mathf.Max(16, size - 16);
        tmp.fontSizeMax = size;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = sizeDelta;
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
        Outline outline = buttonGo.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 1f, 1f, 0.24f);
        outline.effectDistance = new Vector2(2f, -2f);

        Shadow shadow = buttonGo.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.3f);
        shadow.effectDistance = new Vector2(0f, -4f);

        Button btn = buttonGo.AddComponent<Button>();
        btn.targetGraphic = image;
        btn.onClick.AddListener(() => AudioManager.Instance?.PlayUiClick());
        btn.onClick.AddListener(action);
        ColorBlock block = btn.colors;
        block.normalColor = Color.white;
        block.highlightedColor = new Color(0.9f, 0.96f, 1f, 1f);
        block.pressedColor = new Color(0.78f, 0.88f, 0.98f, 1f);
        block.selectedColor = block.highlightedColor;
        block.fadeDuration = 0.06f;
        btn.colors = block;

        buttonGo.AddComponent<UIButtonBounce>();

        GameObject txt = new GameObject("Label");
        txt.transform.SetParent(buttonGo.transform, false);

        TextMeshProUGUI tmp = txt.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset fontAsset = ResolveTmpFont();
        if (fontAsset != null)
        {
            tmp.font = fontAsset;
        }

        tmp.text = title;
        tmp.fontSize = Mathf.Clamp(size.y * 0.33f, 24f, 44f);
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(0.08f, 0.12f, 0.24f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 20;
        tmp.fontSizeMax = Mathf.Clamp(size.y * 0.33f, 24f, 44f);

        RectTransform txrt = txt.GetComponent<RectTransform>();
        txrt.anchorMin = Vector2.zero;
        txrt.anchorMax = Vector2.one;
        txrt.offsetMin = Vector2.zero;
        txrt.offsetMax = Vector2.zero;
    }

    private void CreateShopCard(
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        string title,
        string subtitle,
        string actionTitle,
        Color accentColor,
        UnityEngine.Events.UnityAction action)
    {
        GameObject card = CreateCard(
            parent,
            $"Shop_{title}",
            anchorMin,
            anchorMax,
            Vector2.zero,
            Vector2.zero,
            new Color(0.15f, 0.12f, 0.22f, 0.88f),
            new Color(0.58f, 0.64f, 1f, 0.28f));

        GameObject icon = CreateCard(
            card.transform,
            "Icon",
            new Vector2(0.04f, 0.52f),
            new Vector2(0.18f, 0.9f),
            Vector2.zero,
            Vector2.zero,
            accentColor,
            new Color(1f, 1f, 1f, 0.2f));
        CreateText(icon.transform, "*", 32, new Vector2(0.5f, 0.5f), new Vector2(80f, 70f), FontStyles.Bold, Color.white, TextAlignmentOptions.Center);

        CreateText(card.transform, title, 31, new Vector2(0.23f, 0.79f), new Vector2(320f, 56f), FontStyles.Bold, Color.white, TextAlignmentOptions.Left);
        CreateText(card.transform, subtitle, 24, new Vector2(0.23f, 0.59f), new Vector2(360f, 52f), FontStyles.Normal, new Color(0.86f, 0.9f, 1f), TextAlignmentOptions.Left);
        CreateButton(card.transform, actionTitle, new Vector2(0.83f, 0.2f), new Vector2(140, 56), new Color(0.98f, 0.73f, 0.2f), action);
    }

    private void EnsureTmpFontReady()
    {
        ResolveTmpFont();
    }

    private TMP_FontAsset ResolveTmpFont()
    {
        if (TMP_Settings.defaultFontAsset != null)
        {
            return TMP_Settings.defaultFontAsset;
        }

        if (runtimeFallbackFont != null)
        {
            return runtimeFallbackFont;
        }

        Font builtInFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (builtInFont == null)
        {
            builtInFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        if (builtInFont == null)
        {
            return null;
        }

        try
        {
            runtimeFallbackFont = TMP_FontAsset.CreateFontAsset(builtInFont);
        }
        catch
        {
            runtimeFallbackFont = null;
        }

        return runtimeFallbackFont;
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
