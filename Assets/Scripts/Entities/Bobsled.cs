using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class Bobsled : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    [SerializeField] private int health;

    [SerializeField] private int criticalHealth1;
    [SerializeField] private int criticalHealth2;

    [SerializeField] private SpriteRenderer bobsledAppearance;

    [SerializeField] private Sprite originAppearance;
    [SerializeField] private Sprite criticalAppearance1;
    [SerializeField] private Sprite criticalAppearance2;
    [SerializeField] private Sprite breakAppearance;

    private readonly int bobsledZombieCount = 4;
    [SerializeField] private GameObject bobsledZombie;
    private readonly List<BobsledZombie> bobsledZombies = new();

    /// <summary>
    /// 亮度
    /// </summary>
    public float brightness = 1f;
    /// <summary>
    /// 材质属性块，每个物体都有一个独立的属性块，互不影响
    /// </summary>
    protected MaterialPropertyBlock propertyBlocks;
    /// <summary>
    /// 渲染器
    /// </summary>
    public List<SpriteRenderer> spriteList;
    private static readonly int BrightnessID = Shader.PropertyToID("_Brightness");
    private readonly float flashBrightness = 3f;
    private readonly float flashSpeed = 2f;
    private Coroutine flashCoroutine;

    private readonly float moveSpeed = 0.2f;

    private ZombieSpawner spawner;
    public ZombieSpawner Spawner
    {
        get => spawner;
        set
        {
            spawner = value;
            Vector3 summonPoint = transform.position + new Vector3(-1.2f, 1.35f, 0);
            for (int i = 0; i < bobsledZombieCount; i++)
            {
                GameObject bobsledZombie = ObjectPool.Instance.GetFromPool(this.bobsledZombie.name);
                bobsledZombie.transform.position = summonPoint;
                summonPoint += new Vector3(0.5f, 0, 0);
                BobsledZombie bobsledZombieConfig = bobsledZombie.GetComponent<BobsledZombie>();
                bobsledZombieConfig.bobsled = this;
                bobsledZombies.Add(bobsledZombieConfig);
                BaseZombie zombie = bobsledZombie.GetComponent<BaseZombie>();
                spawner.OnSpawnNewZombie(bobsledZombie);
                zombie.row = row;
                // 图层顺序依次为底座植物，植物，包围植物，僵尸后层（大部分僵尸），雪橇车后层，僵尸中层，雪橇车前层，僵尸前层
                var sortingOrder = i switch
                {
                    0 or 2 => row * 9 + 8,
                    _ => row * 9 + 4,
                };
                zombie.GetComponent<SortingGroup>().sortingOrder = sortingOrder;
                zombie.WaitingStart = false;
            }
        }
    }
    public int row;

    public bool bePushing = true;
    public LineRenderer ice;

    private bool isDead;

    private void Awake()
    {
        propertyBlocks = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        spriteList.Clear();
        SpriteRenderer[] spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true)
        .Where(sr => sr.name != "pips_1")
        .ToArray();
        if (spriteRenderers.Length == 0)
        {
            Debug.LogWarning($"[{nameof(BaseCharacter)}] {gameObject.name} 上找不到任何 SpriteRender 组件");
            return;
        }
        foreach (var sprite in spriteRenderers)
        {
            spriteList.Add(sprite);
        }

        health = maxHealth;
        bobsledAppearance.sprite = originAppearance;
        bePushing = true;
        isDead = false;
    }

    private void Update()
    {
        if (bePushing)
            transform.position = bobsledZombies[0].transform.position + new Vector3(0, -0.45f, 0);
        else
        {
            transform.position += moveSpeed * Time.deltaTime * -transform.right;
            foreach (var zombie in bobsledZombies)
                zombie.transform.position += moveSpeed * Time.deltaTime * -transform.right;
        }
        if (ice == null)
            TakeDamage(100);
        else if (transform.position.x < ice.GetPosition(0).x)
        {
            TakeDamage(100);
        }
    }

    private void OnDisable()
    {
        bobsledZombies.Clear();
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        health -= damage;
        if (health > 0)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            if (gameObject.activeInHierarchy)
                flashCoroutine = StartCoroutine(FlashIEnumerator());

            if (health < criticalHealth2)
                bobsledAppearance.sprite = criticalAppearance2;
            else if (health < criticalHealth1)
                bobsledAppearance.sprite = criticalAppearance1;
            else
                bobsledAppearance.sprite = originAppearance;
        }
        else
        {
            StartCoroutine(Break());
        }
    }

    IEnumerator Break()
    {
        isDead = true;
        bobsledAppearance.sprite = breakAppearance;
        foreach (var zombie in bobsledZombies)
        {
            zombie.IsInvincible = false;
            zombie.LostBobsled();
        }
        yield return new WaitForSeconds(1f);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    /// <summary>
    /// 闪烁协程
    /// </summary>
    /// <returns></returns>
    protected IEnumerator FlashIEnumerator()
    {
        brightness = flashBrightness;
        while (brightness > 1)
        {
            UpdateLight(brightness);
            brightness -= Time.deltaTime * flashSpeed;
            yield return null;
        }
        brightness = 1f;
        UpdateLight(brightness);
    }

    /// <summary>
    /// 设置材质属性块
    /// </summary>
    /// <param name="brightness"></param>
    private void SetPropertyBlock(float brightness)
    {
        for (int i = 0; i < spriteList.Count; i++)
        {
            // 必须先获取 PropertyBlock
            spriteList[i].GetPropertyBlock(propertyBlocks);
            // 修改对应数值
            propertyBlocks.SetFloat(BrightnessID, brightness);
            // 再进行应用
            spriteList[i].SetPropertyBlock(propertyBlocks);
        }
    }

    /// <summary>
    /// 更新灯光
    /// </summary>
    /// <param name="brightness"></param>
    public void UpdateLight(float brightness) => SetPropertyBlock(brightness);

}
