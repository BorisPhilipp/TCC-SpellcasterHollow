using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Gerencia pools de objetos reutilizáveis (efeitos de partículas, projéteis, etc.)
/// para evitar o custo de Instantiate/Destroy repetido durante combate.
///
/// Coloque um único VFXPoolManager na cena (ex: num objeto vazio "Managers").
/// Se não houver nenhum na cena, os feitiços continuam funcionando normalmente:
/// eles caem no fallback de Instantiate/Destroy comum.
/// </summary>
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

    /// <summary>
    /// Retira (ou cria) uma instância do prefab, posiciona no mundo e ativa.
    /// Se "autoDespawnAfter" for maior que zero, o objeto volta à pool sozinho após esse tempo
    /// — use isso apenas para efeitos que NÃO se autogerenciam (ex: não têm SpellImpactVFX).
    /// </summary>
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

    /// <summary>
    /// Devolve a instância para a pool correspondente (ou destrói, se ela não veio de um pool conhecido).
    /// </summary>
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

    /// <summary>
    /// Usa o pool se ele existir na cena; caso contrário faz Instantiate normal
    /// (destruindo depois de "autoDespawnAfter" segundos, se informado).
    /// Chame este método em vez de Instantiate() diretamente ao criar efeitos.
    /// </summary>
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

    /// <summary>
    /// Ponto de entrada recomendado para spawnar efeitos de feitiço (cast/hit/aoe).
    /// Detecta automaticamente se o prefab se autogerencia (tem um IPoolable, como SpellImpactVFX)
    /// e só aplica o timer de fallback quando ele NÃO se autogerencia.
    /// </summary>
    public static GameObject SpawnEffect(GameObject prefab, Vector3 position, Quaternion rotation, float fallbackLifetime)
    {
        if (prefab == null) return null;

        bool selfManaged = prefab.GetComponent<IPoolable>() != null || prefab.GetComponentInChildren<IPoolable>() != null;
        return SpawnOrInstantiate(prefab, position, rotation, selfManaged ? -1f : fallbackLifetime);
    }
}