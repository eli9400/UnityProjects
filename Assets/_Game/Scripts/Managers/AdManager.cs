using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    [Header("Fallback Timings")]
    [SerializeField] private float interstitialCooldownSeconds = 60f;
    [SerializeField] private float rewardedDelaySeconds = 0.9f;
    [SerializeField] private bool simulateAdSuccess = true;

    private float lastInterstitialTime = -999f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public bool CanShowInterstitial()
    {
        return Time.unscaledTime - lastInterstitialTime >= interstitialCooldownSeconds;
    }

    public void TryShowInterstitial(string placement)
    {
        if (!CanShowInterstitial())
        {
            return;
        }

        lastInterstitialTime = Time.unscaledTime;
        Debug.Log($"[AdManager] Interstitial shown (fallback): {placement}");
        AnalyticsManager.Instance?.LogEvent("ad_interstitial", ("placement", placement));
    }

    public void ShowRewarded(string placement, Action<bool> callback)
    {
        StartCoroutine(SimulateRewardedFlow(placement, callback));
    }

    private IEnumerator SimulateRewardedFlow(string placement, Action<bool> callback)
    {
        Debug.Log($"[AdManager] Rewarded requested (fallback): {placement}");
        AnalyticsManager.Instance?.LogEvent("ad_rewarded_request", ("placement", placement));

        float end = Time.unscaledTime + rewardedDelaySeconds;
        while (Time.unscaledTime < end)
        {
            yield return null;
        }

        bool success = simulateAdSuccess;
        Debug.Log($"[AdManager] Rewarded completed (fallback) success={success}");
        AnalyticsManager.Instance?.LogEvent("ad_rewarded_complete", ("placement", placement), ("success", success.ToString()));

        callback?.Invoke(success);
    }
}
