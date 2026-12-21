using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class MagnetShroom : BasePlant
{
    protected float baseDetectedRadius = 2.5f;
    /// <summary>
    /// 探测范围
    /// </summary>
    protected float detectedRadius;
    [SerializeField] protected bool detected;
    /// <summary>
    /// 当前铁器外观
    /// </summary>
    protected SpriteRenderer[] currentIrons = new SpriteRenderer[3];
    protected float baseCooldown = 15f;
    protected float cooldown = 15;
    protected float currentTime = 0;
    protected List<GameObject> zombieList = new();

    protected int absortCount = 1;

    protected BaseShroom shroom;

    protected override void Awake()
    {
        base.Awake();
        shroom = GetComponent<BaseShroom>();
        for (int i = 0; i < currentIrons.Length; i++)
        {
            // 初始化铁器外观（可循环利用）
            currentIrons[i] = new GameObject().AddComponent<SpriteRenderer>();
            currentIrons[i].sortingLayerName = "Character";
            currentIrons[i].sortingOrder = 99;
            currentIrons[i].transform.SetParent(transform);
        }
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        cooldown = baseCooldown;
        detectedRadius = baseDetectedRadius;
        foreach (var item in currentIrons)
        {
            item.sprite = null;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (currentIrons != null)
        {
            for (int i = 0; i < currentIrons.Length; i++)
            {
                if (currentIrons[i] == null)
                    continue;

                currentIrons[i].transform.DOKill();
                Destroy(currentIrons[i].gameObject);
            }
        }
    }

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;

        base.Update();
    }

    protected override void UpdateAction()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        for (int i = 0; i < currentIrons.Length; i++)
        {
            // 清除铁器外观
            currentIrons[i].sprite = null;
            veterancySystem.Experiment += 25;
        }
        // 清除查找标记
        detected = false;
        // 进行一次检测
        UpdateIdle();
        // 如果检测成功
        if (detected)
        {
            // 继续吸取铁器
            Absort();
            return;
        }
        // 否则恢复闲置
        ChangeState(PlantState.Idle);
    }

    protected override void UpdateIdle()
    {
        HandleEnemy();
        HandleLadder();
    }

    private void HandleEnemy()
    {
        // 检测范围内是否存在敌人
        GameObject enemy = FindClostestEnemy();
        if (enemy == null)
            return;

        if (!enemy.TryGetComponent(out BaseCharacter character))
            return;
        if (character.ironArmor.Length == 0)
            return;
        if (!CheckExistIron(character))
            return;

        // 更新检测标记
        detected = true;
        // 刷新冷却
        currentTime = cooldown;
        ChangeState(PlantState.Action);
    }

    private void HandleLadder()
    {
        Ladder[] ladders = FindClostestLadder();
        if (ladders[0] == null)
            return;

        // 更新检测标记
        detected = true;
        // 刷新冷却
        currentTime = cooldown;
        ChangeState(PlantState.Action);
    }

    public void Absort()
    {
        for (int i = 0; i < absortCount; i++)
        {
            // 获取最近的敌人
            GameObject enemy = FindClostestEnemy();
            Ladder[] ladders = FindClostestLadder();
            if (enemy == null && ladders[0] == null)
                return;
            if (enemy != null)
            {
                if (!enemy.TryGetComponent(out BaseCharacter character))
                    return;
                if (character.ironArmor.Length == 0)
                    return;

                if (!CheckExistIron(character))
                    return;
                var (ironSprite, scale, position) = FindAndRemoveIron(character);

                if (ironSprite == null)
                    return;

                for (int j = 0; j < currentIrons.Length; j++)
                {
                    if (currentIrons[j].sprite != null)
                        continue;

                    // 播放吸收动画
                    currentIrons[j].sprite = ironSprite;
                    currentIrons[j].transform.localScale = scale;
                    currentIrons[j].transform.position = position;
                    Vector3 offset = new(Random.Range(-0.2f, 0.5f), 0);
                    currentIrons[j].transform.DOMove(transform.position + offset, 1f).SetLink(gameObject);
                    break;
                }
            }
            else if (ladders[0] != null)
            {
                int ladderIndex = 0;
                for (int j = 0; j < currentIrons.Length && ladderIndex < ladders.Length; j++)
                {
                    if (ladders[ladderIndex] == null || currentIrons[j].sprite != null)
                    {
                        if (ladders[ladderIndex] == null) ladderIndex++;
                        continue;
                    }

                    var (ironSprite, scale, position) = HandleLadderParameter(ladders[ladderIndex].gameObject);

                    ladders[ladderIndex].RemoveLadder();
                    currentIrons[j].sprite = ironSprite;
                    currentIrons[j].transform.localScale = scale;
                    currentIrons[j].transform.position = position;
                    Vector3 offset = new(Random.Range(-0.2f, 0.5f), 0);
                    currentIrons[j].transform.DOMove(transform.position + offset, 1f).SetLink(gameObject);

                    // 销毁或禁用梯子
                    GameEvents.OnReturnToPool(ladders[ladderIndex].name, ladders[ladderIndex].gameObject);
                    ladderIndex++;
                }
            }
        }
        AudioManager.Instance.sfxPool.PlaySFX("magnetshroom");
    }

    /// <summary>
    /// 获取最近含有铁器的敌人
    /// </summary>
    /// <returns></returns>
    private GameObject FindClostestEnemy()
    {
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, detectedRadius, enemyLayer);
        zombieList.Clear();
        foreach (Collider2D coll in colls)
        {
            if (coll == null) continue;
            if (coll.TryGetComponent(out BaseCharacter character))
            {
                if (character.ironArmor == null || character.ironArmor.Length == 0) continue;
                if (!CheckExistIron(character))
                    continue;

                zombieList.Add(coll.gameObject);
            }
        }
        if (zombieList.Count == 0)
            return null;

        GameObject result = zombieList[0];
        float minDistance = Vector2.Distance(transform.position, result.transform.position);

        for (int i = 1; i < zombieList.Count; i++)
        {
            float distance = Vector2.Distance(transform.position, zombieList[i].transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                result = zombieList[i];
            }
        }
        return result;
    }

    /// <summary>
    /// 检查是否存在铁器
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    private bool CheckExistIron(BaseCharacter character)
    {
        foreach (var item in character.ironArmor)
        {
            if (item == null) continue;

            SpriteRenderer spriteRenderer = item.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 查找并移除铁器
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    private (Sprite sprite, Vector3 scale, Vector3 position) FindAndRemoveIron(BaseCharacter character)
    {
        float baseScale = character.originSize / transform.localScale.x;

        // 尝试从防具组件查找
        if (character.TryGetComponent(out Armor armor))
        {
            for (int i = 0; i < character.ironArmor.Length; i++)
            {
                if (character.ironArmor[i] == null) continue;

                Sprite ironSprite = armor.ArmorInstantDisappear(character.ironArmor[i].name);
                if (ironSprite != null)
                {
                    GameObject ironPiece = character.ironArmor[i];
                    Vector3 scale = Vector3.one * (ironPiece.transform.localScale.x * baseScale);
                    float size = scale.x;
                    size = Mathf.Max(size, 1f);
                    scale = new Vector3(size, size, size);
                    return (ironSprite, scale, ironPiece.transform.position);
                }
            }
        }

        // 直接从 SpriteRenderer 查找
        for (int i = 0; i < character.ironArmor.Length; i++)
        {
            if (character.ironArmor[i] == null) continue;

            SpriteRenderer renderer = character.ironArmor[i].GetComponent<SpriteRenderer>();
            if (renderer != null && renderer.sprite != null && renderer.gameObject.activeInHierarchy)
            {
                Sprite ironSprite = renderer.sprite;
                GameObject ironPiece = character.ironArmor[i];
                Vector3 scale = Vector3.one * (ironPiece.transform.localScale.x * baseScale);
                float size = scale.x;
                size = Mathf.Max(size, 1f);
                scale = new Vector3(size, size, size);

                // 触发事件并清除铁器
                character.OnIronItemLost?.Invoke();
                renderer.sprite = null;

                return (ironSprite, scale, ironPiece.transform.position);
            }
        }

        return (null, Vector3.zero, Vector3.zero);
    }

    private (Sprite sprite, Vector3 scale, Vector3 position) HandleLadderParameter(GameObject obj)
    {
        float scale = obj.transform.localScale.x / transform.localScale.x;

        Vector3 size = new(scale, scale, scale);

        Sprite ironSprite = obj.GetComponent<SpriteRenderer>().sprite;
        return (ironSprite, size, obj.transform.position);
    }

    private Ladder[] FindClostestLadder()
    {
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, detectedRadius, Util.ladderLayer);
        List<Ladder> detectedLadder = new();
        Ladder[] result = new Ladder[absortCount];
        int index = 0;
        foreach (Collider2D coll in colls)
        {
            if (coll == null) continue;
            if (!coll.TryGetComponent(out Ladder ladder))
                continue;
            if (ladder.active)
                detectedLadder.Add(ladder);
        }

        if (detectedLadder.Count == 0)
            return result;

        for (int i = 0; i < absortCount; i++)
        {
            if (detectedLadder.Count == 0)
                break;
            Ladder minDistanceLadder = detectedLadder[0];
            float minDistance = Vector2.Distance(transform.position, minDistanceLadder.transform.position);

            for (int j = 1; j < detectedLadder.Count; j++)
            {
                float distance = Vector2.Distance(transform.position, detectedLadder[j].transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    minDistanceLadder = detectedLadder[j];
                }
            }
            result[index++] = minDistanceLadder;
            detectedLadder.Remove(minDistanceLadder);
        }
        return result;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            absortCount = 3;
            cooldown = 9f;
            detectedRadius = baseDetectedRadius * 1.44f;
            return;
        }
        if (upgradeCount == 0)
        {
            absortCount = 1;
            cooldown = baseCooldown;
            detectedRadius = baseDetectedRadius;
        }
        else if (upgradeCount == 1)
        {
            absortCount = 2;
            cooldown = 12f;
            detectedRadius = baseDetectedRadius * 1.2f;
        }
    }

    /// <summary>
    /// 检查是否吸到铁器
    /// </summary>
    public void CheckIron()
    {
        foreach (var iron in currentIrons)
        {
            if (iron.sprite != null)
                return;
        }
        ChangeState(PlantState.Idle);
    }
}
