using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void OnEnable()
    {
        GameEvents.OnReturnToPool += ReturnToPool;
    }

    private void OnDisable()
    {
        GameEvents.OnReturnToPool -= ReturnToPool;
    }

    // 字典存储物体队列
    private readonly Dictionary<string, Queue<GameObject>> poolDict = new();
    private readonly HashSet<GameObject> activeObject = new();

    /// <summary>
    /// 预制体缓存
    /// </summary>
    private readonly Dictionary<string, GameObject> prefabCache = new();

    /// <summary>
    /// 默认预生成数量
    /// </summary>
    private readonly int defaultCount = 2;

    /// <summary>
    /// 从对象池里获取指定 key 对象
    /// </summary>
    /// <param name="key">预制体名称</param>
    /// <param name="path">预制体路径（不填就使用内置路径库）</param>
    /// <returns></returns>
    public GameObject GetFromPool(string key)
    {
        //Debug.Log($"[ObjectPool] 尝试从字典中获取对象: {key}");
        // 尝试从字典中获取对象
        if (poolDict.TryGetValue(key, out Queue<GameObject> pool))
        {
            if (pool.Count > 0)
            {
                GameObject obj = pool.Dequeue();
                obj.transform.position = new Vector3(9999, 9999);
                obj.SetActive(true);
                activeObject.Add(obj);
                return obj;
            }
            else
            {
                //Debug.LogWarning($"[{key}] 池子空了，现场创建");
                // 创建新对象
                GameObject prefab = GetPrefabByKey(key);
                if (prefab != null)
                {
                    GameObject newObj = Instantiate(prefab, transform);
                    newObj.transform.position = new Vector3(9999, 9999);
                    newObj.SetActive(true);
                    activeObject.Add(newObj);
                    return newObj;
                }
            }
        }
        else
        {
            // 新建一个对象池
            Queue<GameObject> newPool = new();
            // 默认新建几个进池
            for (int i = 0; i < defaultCount; i++)
            {
                GameObject prefab = GetPrefabByKey(key);
                if (prefab == null)
                    return null;
                // 新建对象
                GameObject obj = Instantiate(prefab, transform);
                obj.SetActive(false);
                newPool.Enqueue(obj);
            }
            // 将该对象池存入字典
            poolDict[key] = newPool;
            GameObject returnObj = newPool.Dequeue();
            returnObj.transform.position = new Vector3(9999, 9999);
            returnObj.SetActive(true);
            activeObject.Add(returnObj);
            return returnObj;
        }
        return null;
    }

    /// <summary>
    /// 丢回对象池
    /// </summary>
    /// <param name="key"></param>
    /// <param name="obj"></param>
    public void ReturnToPool(string key, GameObject obj)
    {
        //Debug.Log($"{obj.name} {obj.GetInstanceID()} 准备返回对象池");
        if (obj == null)
        {
            Debug.LogWarning("警告：调用返回对象池方法时传入的对象为空！");
            return;
        }

        if (!obj.activeSelf)
            return;

        key = key.Replace("(Clone)", "").Trim();
        if (!poolDict.TryGetValue(key, out Queue<GameObject> pool))
        {
            Debug.LogWarning($"警告：对象池字典中不存在对象 {key}");
            return;
        }

        // 注意，有可能出现同一个实例被重复引用，必须进行检测，不然会出现问题！！！
        foreach (var item in pool)
        {
            if (ReferenceEquals(item, obj))
            {
                Debug.LogWarning($"[Pool] 实例 {obj.name} {obj.GetInstanceID()} 已在池中，拒绝重复入池");
                return;
            }
        }

        if (!obj.TryGetComponent<IReturnable>(out var returnInterface))
            returnInterface = obj.GetComponentInChildren<IReturnable>();
        returnInterface?.ReturnToPool();

        if (obj.TryGetComponent<Animator>(out var anim))
        {
            anim.Rebind();
            anim.Update(0f);
        }
        obj.transform.SetParent(transform);
        obj.SetActive(false);
        pool.Enqueue(obj);
        if (activeObject.Contains(obj))
            activeObject.Remove(obj);
        //Debug.Log($"{obj.name} {obj.GetInstanceID()} 返回对象池成功");
    }

    /// <summary>
    /// 通过关键字从对象池列表获取预制体，用于在对象池空了时临时新建一个物体。
    /// </summary>
    /// <param name="key">预制体名称</param>
    /// <param name="path">预制体路径（不填就使用内置路径库）</param>
    /// <returns></returns>
    private GameObject GetPrefabByKey(string key, string path = null)
    {
        string normalizedKey = key.Replace("(Clone)", "").Trim();
        if (prefabCache.TryGetValue(normalizedKey, out GameObject gameObject))
            return gameObject;

        if(path != null)
        {
            string wholePath = $"{path}/{key}";
            gameObject = Resources.Load<GameObject>(wholePath);
        }
        else
        {
            string[] paths = new string[]
            {
            $"Prefabs/ConstructionTip/{normalizedKey}",
            $"Prefabs/Construction/{normalizedKey}",
            $"Prefabs/PlantTip/{normalizedKey}",
            $"Prefabs/Plant/{normalizedKey}",
            $"Prefabs/ZombieTip/{normalizedKey}",
            $"Prefabs/Zombie/{normalizedKey}",
            $"Prefabs/Bullet/{normalizedKey}",
            $"Prefabs/RedAlert2/{normalizedKey}",
            $"Prefabs/RedAlert2/Skill/{normalizedKey}",
            $"Prefabs/Particle/{normalizedKey}",
            $"Prefabs/{normalizedKey}"
            };

            foreach (string p in paths)
            {
                gameObject = Resources.Load<GameObject>(p);
                if (gameObject != null)
                    break;
            }
        }

        if (gameObject == null)
            Debug.LogError($"未找到预制体: {normalizedKey}");

        prefabCache[normalizedKey] = gameObject;

        return gameObject;
    }

    /// <summary>
    /// 将所有取出的对象返回对象池
    /// </summary>
    public void ReturnAll()
    {
        if (activeObject == null || activeObject.Count == 0)
            return;

        activeObject.RemoveWhere(o => o == null);

        var tempList = new List<GameObject>(activeObject);
        foreach (var i in tempList)
        {
            if (i == null)
                continue;

            ReturnToPool(i.name, i);
        }
    }

    /// <summary>
    /// 将预览的物体返回对象池
    /// </summary>
    public void ReturnAllPreviewObject()
    {
        if (activeObject == null || activeObject.Count == 0)
            return;

        // 清掉被 Destroy 掉但还留在集合里的死引用
        activeObject.RemoveWhere(o => o == null);

        var tempList = new List<GameObject>(activeObject);
        foreach (var i in tempList)
        {
            if (i == null)
                continue;

            if (!i.TryGetComponent(out IPreviewObject previewObject))
                continue;

            if (previewObject.WaitingStart)
                ReturnToPool(i.name, i);
        }
    }

    /// <summary>
    /// 裁剪对象池，每个池最多留 maxPerKey 个，超出的销毁
    /// </summary>
    public void TrimPools(int maxPerKey = 12)
    {
        foreach (var kv in poolDict)
        {
            Queue<GameObject> queue = kv.Value;
            while (queue.Count > maxPerKey)
            {
                GameObject obj = queue.Dequeue();
                if (obj != null)
                    Destroy(obj);
            }
        }

        // 清掉已被 Destroy 但还挂在 activeObject 里的死引用
        activeObject.RemoveWhere(o => o == null);
    }
}
