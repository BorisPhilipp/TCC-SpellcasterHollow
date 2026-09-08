using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// Gerencia pools de objetos reutilizáveis
public class VFXPoolManager : MonoBehaviour
{
    public static VFXPoolManager Instance { get; private set; }

    [System.Serializable]
    public class PoolEntry
    {
        public GameObject prefab;
        public int prewarmCount = 5;
    }

    [Header("Pré-aquecimento (opcional)")]
    [Tooltip("Prefabs de efeito que devem ser criados antecipadamente para evitar engasgos no primeiro uso")]
    public List<PoolEntry> prewarmPools = new List<PoolEntry>();

    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        foreach (PoolEntry entry in prewarmPools)
        {
            if (entry.prefab == null) continue;

            for (int i = 0; i < entry.prewarmCount; i++)
            {
                GameObject obj = CreateInstance(entry.prefab);
                obj.SetActive(false);
                GetOrCreateQueue(entry.prefab).Enqueue(obj);
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private Queue<GameObject> GetOrCreateQueue(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
        }
        return queue;
    }

    private GameObject CreateInstance(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, transform);
        instanceToPrefab[obj] = prefab;
        return obj;
    }
    
    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, float autoDespawnAfter = -1f)
    {
        if (prefab == null) return null;

        Queue<GameObject> queue = GetOrCreateQueue(prefab);
        GameObject obj = queue.Count > 0 ? queue.Dequeue() : CreateInstance(prefab);

        obj.transform.SetParent(null);
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        foreach (IPoolable poolable in obj.GetComponentsInChildren<IPoolable>(true))
        {
            poolable.OnSpawn();
        }

        if (autoDespawnAfter > 0f)
        {
            StartCoroutine(DespawnAfter(obj, autoDespawnAfter));
        }

        return obj;
    }

    private System.Collections.IEnumerator DespawnAfter(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Despawn(obj);
    }
    
    public void Despawn(GameObject obj)
    {
        if (obj == null || !obj.activeSelf) return;

        foreach (IPoolable poolable in obj.GetComponentsInChildren<IPoolable>(true))
        {
            poolable.OnDespawn();
        }

        obj.SetActive(false);

        if (instanceToPrefab.TryGetValue(obj, out GameObject prefab))
        {
            obj.transform.SetParent(transform);
            GetOrCreateQueue(prefab).Enqueue(obj);
        }
        else
        {
            Destroy(obj);
        }
    }
    
    public static GameObject SpawnOrInstantiate(GameObject prefab, Vector3 position, Quaternion rotation, float autoDespawnAfter = -1f)
    {
        if (prefab == null) return null;

        if (Instance != null)
        {
            return Instance.Spawn(prefab, position, rotation, autoDespawnAfter);
        }

        GameObject obj = Instantiate(prefab, position, rotation);
        if (autoDespawnAfter > 0f)
        {
            Destroy(obj, autoDespawnAfter);
        }
        return obj;
    }
    
    public static GameObject SpawnEffect(GameObject prefab, Vector3 position, Quaternion rotation, float fallbackLifetime)
    {
        if (prefab == null) return null;

        bool selfManaged = prefab.GetComponent<IPoolable>() != null || prefab.GetComponentInChildren<IPoolable>() != null;
        return SpawnOrInstantiate(prefab, position, rotation, selfManaged ? -1f : fallbackLifetime);
    }
}