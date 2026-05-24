using UnityEngine;

[DisallowMultipleComponent]
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private const string HighScoreKey = "save.high_score";
    private const string SoftCoinsKey = "save.soft_coins";
    private const string LastRunScoreKey = "save.last_run_score";
    private const string LastRunDistanceKey = "save.last_run_distance";
    private const string LastRunCoinsKey = "save.last_run_coins";
    private const string XpKey = "save.xp";
    private const string LevelKey = "save.level";
    private const string SelectedSkinKey = "save.selected_skin";
    private const string UnlockedSkinsMaskKey = "save.unlocked_skin_mask";
    private const string DailyClaimTicksKey = "save.daily_claim_ticks";
    private const string DailyStreakKey = "save.daily_streak";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public int GetHighScore() => PlayerPrefs.GetInt(HighScoreKey, 0);
    public void SetHighScore(int value) => PlayerPrefs.SetInt(HighScoreKey, Mathf.Max(0, value));

    public int GetSoftCoins() => PlayerPrefs.GetInt(SoftCoinsKey, 0);
    public void SetSoftCoins(int value) => PlayerPrefs.SetInt(SoftCoinsKey, Mathf.Max(0, value));

    public void AddSoftCoins(int value)
    {
        if (value == 0)
        {
            return;
        }

        SetSoftCoins(GetSoftCoins() + value);
    }

    public void SetLastRunScore(int value) => PlayerPrefs.SetInt(LastRunScoreKey, Mathf.Max(0, value));
    public int GetLastRunScore() => PlayerPrefs.GetInt(LastRunScoreKey, 0);

    public void SetLastRunDistance(float value) => PlayerPrefs.SetFloat(LastRunDistanceKey, Mathf.Max(0f, value));
    public float GetLastRunDistance() => PlayerPrefs.GetFloat(LastRunDistanceKey, 0f);

    public void SetLastRunCoins(int value) => PlayerPrefs.SetInt(LastRunCoinsKey, Mathf.Max(0, value));
    public int GetLastRunCoins() => PlayerPrefs.GetInt(LastRunCoinsKey, 0);

    public int GetXp() => PlayerPrefs.GetInt(XpKey, 0);
    public void SetXp(int value) => PlayerPrefs.SetInt(XpKey, Mathf.Max(0, value));

    public int GetLevel() => Mathf.Max(1, PlayerPrefs.GetInt(LevelKey, 1));
    public void SetLevel(int value) => PlayerPrefs.SetInt(LevelKey, Mathf.Max(1, value));

    public int GetSelectedSkin() => Mathf.Max(0, PlayerPrefs.GetInt(SelectedSkinKey, 0));
    public void SetSelectedSkin(int value) => PlayerPrefs.SetInt(SelectedSkinKey, Mathf.Max(0, value));

    public int GetUnlockedSkinsMask() => PlayerPrefs.GetInt(UnlockedSkinsMaskKey, 1);
    public void SetUnlockedSkinsMask(int mask) => PlayerPrefs.SetInt(UnlockedSkinsMaskKey, mask == 0 ? 1 : mask);

    public long GetDailyClaimTicks()
    {
        string raw = PlayerPrefs.GetString(DailyClaimTicksKey, "0");
        if (!long.TryParse(raw, out long ticks))
        {
            return 0;
        }

        return ticks;
    }
    public void SetDailyClaimTicks(long ticks) => PlayerPrefs.SetString(DailyClaimTicksKey, ticks.ToString());

    public int GetDailyStreak() => Mathf.Max(0, PlayerPrefs.GetInt(DailyStreakKey, 0));
    public void SetDailyStreak(int streak) => PlayerPrefs.SetInt(DailyStreakKey, Mathf.Max(0, streak));

    public void Flush()
    {
        PlayerPrefs.Save();
    }
}
