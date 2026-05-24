using System.Collections.Generic;
using System.Text;
using UnityEngine;

[DisallowMultipleComponent]
public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager Instance { get; private set; }

    private readonly Dictionary<string, int> counters = new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void LogEvent(string eventName, params (string key, string value)[] props)
    {
        if (string.IsNullOrWhiteSpace(eventName))
        {
            return;
        }

        if (!counters.ContainsKey(eventName))
        {
            counters[eventName] = 0;
        }

        counters[eventName]++;

        StringBuilder sb = new StringBuilder();
        sb.Append("[Analytics] ").Append(eventName).Append(" #").Append(counters[eventName]);

        if (props != null && props.Length > 0)
        {
            sb.Append(" | ");
            for (int i = 0; i < props.Length; i++)
            {
                sb.Append(props[i].key).Append('=').Append(props[i].value);
                if (i < props.Length - 1)
                {
                    sb.Append(", ");
                }
            }
        }

        Debug.Log(sb.ToString());
    }
}
