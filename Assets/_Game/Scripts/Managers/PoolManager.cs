using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    private class PoolData
    {
        public string Key;
        public Func<GameObject> Factory;
        public Queue<GameObject> Queue = new Queue<GameObject>();
        public Transform Root;
    }

    private readonly Dictionary<string, PoolData> pools = new Dictionary<string, PoolData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterFactory(string key, Func<GameObject> factory, int warmCount)
    {
        if (string.IsNullOrWhiteSpace(key) || factory == null)
        {
            return;
        }

        if (pools.ContainsKey(key))
        {
            return;
        }

        PoolData data = new PoolData
        {
            Key = key,
            Factory = factory,
            Root = new GameObject($"Pool_{key}").transform
        };
        data.Root.SetParent(transform, false);
        pools[key] = data;

        for (int i = 0; i < warmCount; i++)
        {
            GameObject obj = CreateNew(data);
            ReturnToPool(key, obj);
        }
    }

    public GameObject GetFromPool(string key, Vector3 position, Quaternion rotation, Transform parent = null)
    {
        if (!pools.TryGetValue(key, out PoolData data))
        {
            Debug.LogWarning($"Pool key not found: {key}");
            return null;
        }

        GameObject obj = data.Queue.Count > 0 ? data.Queue.Dequeue() : CreateNew(data);
        obj.transform.SetParent(parent, worldPositionStays: false);
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    public void ReturnToPool(string key, GameObject obj)
    {
        if (obj == null)
        {
            return;
        }

        if (!pools.TryGetValue(key, out PoolData data))
        {
            Destroy(obj);
            return;
        }

        obj.SetActive(false);
        obj.transform.SetParent(data.Root, false);
        data.Queue.Enqueue(obj);
    }

    public void ReturnUsingMarker(PooledItem marker)
    {
        if (marker == null)
        {
            return;
        }

        ReturnToPool(marker.PoolKey, marker.gameObject);
    }

    private GameObject CreateNew(PoolData data)
    {
        GameObject obj = data.Factory.Invoke();
        if (obj == null)
        {
            return null;
        }

        PooledItem marker = obj.GetComponent<PooledItem>();
        if (marker == null)
        {
            marker = obj.AddComponent<PooledItem>();
        }

        marker.PoolKey = data.Key;
        obj.SetActive(false);
        obj.transform.SetParent(data.Root, false);
        return obj;
    }
}
