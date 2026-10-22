using System.Collections.Generic;
using UnityEngine;

public class ParticlePool : MonoBehaviour
{
    public static ParticlePool Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void OnEnable()
    {
        GameEvents.OnReturnToPool += ReturnPool;
    }

    private void OnDisable()
    {
        GameEvents.OnReturnToPool -= ReturnPool;
    }

    private readonly Dictionary<string, Queue<GameObject>> poolDict = new();

    /// <summary>
    /// 获取粒子
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public GameObject GetFromPool(string key)
    {
        // 尝试从字典中获取对象
        if (poolDict.TryGetValue(key, out Queue<GameObject> pool))
        {
            if (pool.Count > 0)
            {
                GameObject particle = pool.Dequeue();
                particle.SetActive(true);
                return particle;
            }
            else
            {
                // 创建新对象
                GameObject particle = GetPrefabByKey(key);
                if (particle != null)
                {
                    GameObject newParticle = Instantiate(particle, transform);
                    return newParticle;
                }
            }
        }
        else
        {
            var tempParticles = new List<GameObject>();
            // 新建一个对象池
            Queue<GameObject> newPool = new();
            // 默认新建 5 个进池
            for (int i = 0; i < 5; i++)
            {
                GameObject prefab = GetPrefabByKey(key);
                if (prefab == null)
                    return null;
                // 新建对象
                GameObject obj = Instantiate(prefab, transform);
                tempParticles.Add(obj);
                newPool.Enqueue(obj);
            }
            // 将该对象池存入字典
            poolDict[key] = newPool;
            foreach (var obj in tempParticles)
            {
                obj.SetActive(false);
            }
            GameObject returnParticle = newPool.Dequeue();
            returnParticle.SetActive(true);
            return returnParticle;
        }
        return null;
    }

    /// <summary>
    /// 丢回粒子池
    /// </summary>
    /// <param name="key"></param>
    /// <param name="obj"></param>
    public void ReturnPool(string key, GameObject obj)
    {
        if (obj == null)
        {
            //Debug.LogWarning("警告：调用返回粒子池方法时传入的对象为空！");
            return;
        }

        key = key.Replace("(Clone)", "").Trim();
        if (!poolDict.TryGetValue(key, out Queue<GameObject> pool))
        {
            //Debug.LogWarning($"警告：粒子池字典中不存在对象 {key}");
            return;
        }

        // 注意，有可能出现同一个实例被重复引用，必须进行检测，不然会出现问题！！！
        foreach (var item in pool)
        {
            if (ReferenceEquals(item, obj))
            {
                //Debug.LogWarning($"[Pool] 实例 {obj.name} {obj.GetInstanceID()} 已在池中，拒绝重复入池");
                return;
            }
        }
        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    /// <summary>
    /// 通过关键字从对象池列表获取预制体，用于在对象池空了时临时新建一个物体。
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    private GameObject GetPrefabByKey(string key)
    {
        GameObject gameObject = Resources.Load<GameObject>($"Prefabs/Particle/{key.Replace("(Clone)", "").Trim()}");
        return gameObject;
    }
}
