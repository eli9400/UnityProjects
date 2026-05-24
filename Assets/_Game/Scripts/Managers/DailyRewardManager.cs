using System;
using UnityEngine;

[DisallowMultipleComponent]
public class DailyRewardManager : MonoBehaviour
{
    public static DailyRewardManager Instance { get; private set; }

    [SerializeField] private int[] rewardTable = { 20, 30, 40, 50, 65, 80, 120 };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public bool CanClaimNow()
    {
        long ticks = SaveManager.Instance.GetDailyClaimTicks();
        if (ticks <= 0)
        {
            return true;
        }

        DateTime last = new DateTime(ticks, DateTimeKind.Utc);
        return DateTime.UtcNow - last >= TimeSpan.FromHours(24);
    }

    public bool TryClaimReward(out int amount, out int streak)
    {
        amount = 0;
        streak = SaveManager.Instance.GetDailyStreak();

        if (!CanClaimNow())
        {
            return false;
        }

        long ticks = SaveManager.Instance.GetDailyClaimTicks();
        DateTime now = DateTime.UtcNow;

        if (ticks > 0)
        {
            DateTime last = new DateTime(ticks, DateTimeKind.Utc);
            if (now - last > TimeSpan.FromHours(48))
            {
                streak = 0;
            }
        }

        streak = Mathf.Clamp(streak + 1, 1, rewardTable.Length);
        amount = rewardTable[streak - 1];

        SaveManager.Instance.SetDailyStreak(streak);
        SaveManager.Instance.SetDailyClaimTicks(now.Ticks);
        SaveManager.Instance.Flush();

        return true;
    }

    public TimeSpan TimeUntilNextClaim()
    {
        long ticks = SaveManager.Instance.GetDailyClaimTicks();
        if (ticks <= 0)
        {
            return TimeSpan.Zero;
        }

        DateTime next = new DateTime(ticks, DateTimeKind.Utc).AddHours(24);
        TimeSpan delta = next - DateTime.UtcNow;
        return delta < TimeSpan.Zero ? TimeSpan.Zero : delta;
    }
}
