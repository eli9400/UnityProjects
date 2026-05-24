using UnityEngine;

[DisallowMultipleComponent]
public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance { get; private set; }

    private readonly Color[] skinColors =
    {
        new Color(0.2f, 0.85f, 1f),
        new Color(1f, 0.45f, 0.25f),
        new Color(0.4f, 1f, 0.45f),
        new Color(1f, 0.82f, 0.25f),
        new Color(0.9f, 0.4f, 1f)
    };

    private readonly int[] unlockLevels = { 1, 2, 4, 6, 8 };

    private int unlockedMask;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        unlockedMask = SaveManager.Instance.GetUnlockedSkinsMask();
        if ((unlockedMask & 1) == 0)
        {
            unlockedMask |= 1;
            SaveManager.Instance.SetUnlockedSkinsMask(unlockedMask);
        }

        UnlockSkinsForLevel(ProgressionManager.Instance != null ? ProgressionManager.Instance.Level : SaveManager.Instance.GetLevel());
    }

    public Color GetSkinColor(int index)
    {
        index = Mathf.Clamp(index, 0, skinColors.Length - 1);
        return skinColors[index];
    }

    public int GetSelectedSkinIndex()
    {
        int index = SaveManager.Instance.GetSelectedSkin();
        return Mathf.Clamp(index, 0, skinColors.Length - 1);
    }

    public bool IsUnlocked(int index)
    {
        if (index < 0 || index >= skinColors.Length)
        {
            return false;
        }

        return (unlockedMask & (1 << index)) != 0;
    }

    public void TrySelectSkin(int index)
    {
        if (!IsUnlocked(index))
        {
            UIManager.Instance.ShowToast($"Skin {index + 1} locked");
            return;
        }

        SaveManager.Instance.SetSelectedSkin(index);
        SaveManager.Instance.Flush();
        UIManager.Instance.ShowToast($"Skin {index + 1} selected");
    }

    public void UnlockSkinsForLevel(int level)
    {
        for (int i = 0; i < unlockLevels.Length && i < skinColors.Length; i++)
        {
            if (level >= unlockLevels[i])
            {
                unlockedMask |= (1 << i);
            }
        }

        SaveManager.Instance.SetUnlockedSkinsMask(unlockedMask);
        SaveManager.Instance.Flush();
    }

    public void ApplySelectedSkin(PlayerController player)
    {
        if (player == null)
        {
            return;
        }

        int index = GetSelectedSkinIndex();
        player.ApplySkinColor(GetSkinColor(index));
    }
}
