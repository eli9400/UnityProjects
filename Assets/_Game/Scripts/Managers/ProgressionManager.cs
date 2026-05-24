using UnityEngine;

[DisallowMultipleComponent]
public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance { get; private set; }

    [SerializeField] private int baseXpPerLevel = 120;
    [SerializeField] private float xpGrowthFactor = 1.22f;

    public int Level { get; private set; }
    public int XpInLevel { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Level = SaveManager.Instance.GetLevel();
        XpInLevel = SaveManager.Instance.GetXp();
    }

    public int GetXpRequiredForCurrentLevel()
    {
        return Mathf.RoundToInt(baseXpPerLevel * Mathf.Pow(xpGrowthFactor, Level - 1));
    }

    public float GetLevelProgress01()
    {
        int required = Mathf.Max(1, GetXpRequiredForCurrentLevel());
        return Mathf.Clamp01((float)XpInLevel / required);
    }

    public void AddXp(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        XpInLevel += amount;

        while (XpInLevel >= GetXpRequiredForCurrentLevel())
        {
            XpInLevel -= GetXpRequiredForCurrentLevel();
            Level++;
            SkinManager.Instance.UnlockSkinsForLevel(Level);
            UIManager.Instance.ShowToast($"Level Up! {Level}");
        }

        SaveManager.Instance.SetLevel(Level);
        SaveManager.Instance.SetXp(XpInLevel);
        SaveManager.Instance.Flush();
    }
}
