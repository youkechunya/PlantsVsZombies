using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Armor : MonoBehaviour
{
    [Header("防具配置")]
    [SerializeField] private ArmorData primaryArmor;
    [SerializeField] private ArmorData secondaryArmor;

    /// <summary>
    /// 防具列表与防具优先级
    /// </summary>
    [SerializeField] private ArmorData[] armors;

    /// <summary>
    /// 本体
    /// </summary>
    private BaseZombie character;

    private void Awake()
    {
        character = GetComponent<BaseZombie>();

        if (primaryArmor == null && secondaryArmor == null)
        {
            Debug.LogError("未设置任何防具！");
            return;
        }

        bool hasPrimary = primaryArmor != null && primaryArmor.armor != null;
        bool hasSecondary = secondaryArmor != null && secondaryArmor.armor != null;

        if (!hasPrimary && !hasSecondary)
        {
            Debug.LogError("所有防具的 armor 引用为空！");
            return;
        }

        // 默认二类防具优先被攻击
        if (!hasSecondary && hasPrimary)
            armors = new[] { primaryArmor };
        else if (hasSecondary && !hasPrimary)
            armors = new[] { secondaryArmor };
        else
            armors = new[] { secondaryArmor, primaryArmor };
    }

    private void OnEnable()
    {
        foreach (var armor in armors)
        {
            if (armor == null) continue;
            armor.Initialize();
        }
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="damage"></param>
    /// <param name="hitPoint"></param>
    /// <param name="damageType"></param>
    public void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        // 遍历防具列表
        if (armors.All(a => a.currentHP <= 0))
        {
            character.TakeDamage(attacker, damage, hitPoint, DamageType.True);
            return;
        }

        // 获取当前防具
        var activeArmor = armors.FirstOrDefault(a => a.currentHP > 0);

        if (activeArmor == null)
            return;

        // 如果当前为二类防具
        if (activeArmor.type == ArmorData.ArmorType.II)
        {
            // 如果是穿透伤害
            if (damageType == DamageType.Penetrate)
            {
                // 搜索一类防具
                activeArmor = armors.FirstOrDefault(a => a.type == ArmorData.ArmorType.I && a.currentHP > 0);
                // 如果存在一类防具
                if (activeArmor != null)
                {
                    ArmorDefend(activeArmor, attacker, damage, hitPoint);
                }
                // 本体承受伤害
                else
                {
                    character.TakeDamage(attacker, damage, hitPoint, DamageType.True);
                }
            }
            // 如果不是穿透伤害且为二类防具，则判断角度由决定由防具还是本体承受伤害
            else
            {
                // 如果被二类防具挡住则免疫此次攻击的减速中毒和冰冻效果
                if (activeArmor.IsInDefenseRange(GetHitAngle(activeArmor.checkPoint, hitPoint)))
                {
                    ArmorDefend(activeArmor, attacker, damage, hitPoint);
                }
                else
                {
                    character.TakeDamage(attacker, damage, hitPoint, DamageType.True);
                }
            }
        }
        // 否则只剩一类防具
        else
        {
            ArmorDefend(activeArmor, attacker, damage, hitPoint);
        }
    }

    private void ArmorDefend(ArmorData activeArmor, GameObject attacker, int damage, Vector2 hitPoint)
    {
        // 计算防具受到的实际伤害
        int actualDamage = Mathf.Min(damage, activeArmor.currentHP);
        // 计算溢出伤害
        int overflow = damage - actualDamage;
        activeArmor.currentHP -= actualDamage;
        character.OnHealthBarUpdate?.Invoke();
        // 播放受击音效
        PlayHitSound(activeArmor);
        // 更新防具外观
        UpdateAppearance(activeArmor);
        if (character.spawner != null)
        {
            // 更新波长
            UpdateWaveHP(actualDamage);
        }

        if (overflow > 0)
            character.TakeDamage(attacker, overflow, hitPoint, DamageType.True);

        if (activeArmor.currentHP <= 0)
        {
            BreakArmor(activeArmor);
        }
    }

    public int GetArmorHPForWaveHP()
    {
        int result = 0;
        foreach (var item in armors)
        {
            if (item.type == ArmorData.ArmorType.II)
                result += (int)(item.currentHP * 0.2f);
            else
                result += item.currentHP;
        }
        return result;
    }

    /// <summary>
    /// 获取防具剩余血量
    /// </summary>
    /// <returns></returns>
    public int GetArmorHPRemain()
    {
        int result = 0;
        foreach (var item in armors)
        {
            result += item.currentHP;
        }
        return result;
    }

    /// <summary>
    /// 计算对当前波的血量影响
    /// </summary>
    /// <param name="actualDamage"></param>
    private void UpdateWaveHP(int actualDamage)
    {
        // 判断当前敌人是否在当前波
        if (character.belongingWave != character.spawner.Wave)
            return;

        character.spawner.DeductCurrentWaveHP(actualDamage);
    }

    /// <summary>
    /// 更新外观
    /// </summary>
    /// <param name="activeArmor"></param>
    private void UpdateAppearance(ArmorData activeArmor)
    {
        activeArmor.armor.GetComponent<SpriteRenderer>().sprite = activeArmor.GetCurrentAppearance();
    }

    /// <summary>
    /// 播放受击音效
    /// </summary>
    /// <param name="activeArmor"></param>
    private void PlayHitSound(ArmorData activeArmor)
    {
        if (activeArmor.hitSounds == null || activeArmor.hitSounds.Length == 0)
            return;
        if (AudioManager.Instance == null || AudioManager.Instance.sfxPool == null)
            return;

        int randomSound = Random.Range(0, activeArmor.hitSounds.Length);
        AudioClip clip = activeArmor.hitSounds[randomSound];

        if (clip == null)
            return;

        AudioManager.Instance.sfxPool.PlaySFX(clip.name);
    }

    /// <summary>
    /// 获取受击点到防具的角度
    /// </summary>
    /// <param name="hitPoint"></param>
    /// <returns></returns>
    private float GetHitAngle(Transform armor, Vector2 hitPoint)
    {
        Vector2 direction = (hitPoint - (Vector2)armor.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return (angle + 360) % 360;
    }

    /// <summary>
    /// 防具损坏
    /// </summary>
    /// <param name="armor"></param>
    private void BreakArmor(ArmorData armor)
    {
        character.OnArmorBreak?.Invoke();

        SpriteRenderer spriteRenderer = armor.armor.GetComponent<SpriteRenderer>();

        if (spriteRenderer.sprite == null)
            return;

        spriteRenderer.sprite = null;

        SpawnParticle(ObjectName.Prop, armor.centerPoint, armor.GetCurrentAppearance(), armor.dropSize);
    }

    public void BeCharred()
    {
        foreach (var armor in armors)
        {
            if (armor.currentHP <= 0)
                continue;

            if (character.spawner.Wave == character.belongingWave)
                character.spawner.DeductCurrentWaveHP(armor.currentHP);
        }
    }

    public int GetMaxHealth() => armors.Sum(a => a.maxHP);

    public int GetCurrentHealth() => armors.Sum(a => a.currentHP);

    public void BreakAllArmor()
    {
        foreach (var armor in armors)
        {
            BreakArmor(armor);
        }
    }

    /// <summary>
    /// 防具直接消失（如磁力菇吸取铁器）
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public Sprite ArmorInstantDisappear(string name)
    {
        foreach (var armor in armors)
        {
            if (armor.armor.name == name)
            {
                Sprite result = armor.armor.GetComponent<SpriteRenderer>().sprite;
                armor.armor.GetComponent<SpriteRenderer>().sprite = null;
                if (character.belongingWave == character.spawner.Wave)
                    character.spawner.DeductCurrentWaveHP(armor.currentHP);
                armor.currentHP = 0;
                character.OnArmorBreak?.Invoke();
                character.OnHealthBarUpdate?.Invoke();
                return result;
            }
        }
        return null;
    }

    public bool IsBlockBuff(Vector2 hitPoint)
    {
        if (armors.All(a => a.currentHP <= 0))
            return false;

        var activeArmor = armors.FirstOrDefault(a => a.currentHP > 0);
        if (activeArmor == null) return false;

        if (activeArmor.type == ArmorData.ArmorType.II)
            return activeArmor.IsInDefenseRange(GetHitAngle(activeArmor.checkPoint, hitPoint));
        return false;
    }

    private void SpawnParticle(string name, Transform spawnPoint, Sprite sprite, float size)
    {
        if (spawnPoint == null)
            return;
        if (sprite == null)
            return;
        var obj = ObjectPool.Instance.GetFromPool(name);
        if (obj == null)
            return;
        obj.transform.position = spawnPoint.position;
        if (!obj.TryGetComponent<ParticleSystem>(out var particle))
            return;
        particle.textureSheetAnimation.SetSprite(0, sprite);
        particle.collision.SetPlane(0, LevelManager.Instance.rows[character.Row].transform);
        if (particle.TryGetComponent<ParticleSystemRenderer>(out var particleSystemRenderer))
            particleSystemRenderer.sortingOrder = character.sortingGroup.sortingOrder + 1;
        var mainParticle = particle.main;
        mainParticle.startSize = size;
        particle.Play();
    }

    /// <summary>
    /// 导出各防具当前血量（顺序和内部 armors 一致）
    /// </summary>
    public List<int> GetArmorHPs()
    {
        List<int> result = new();
        if (armors == null)
            return result;

        foreach (ArmorData armor in armors)
        {
            if (armor != null)
                result.Add(armor.currentHP);
        }
        return result;
    }

    /// <summary>
    /// 读档恢复各防具血量并刷新外观
    /// </summary>
    public void RestoreArmorHPs(List<int> hps)
    {
        if (hps == null || armors == null)
            return;

        for (int i = 0; i < armors.Length; i++)
        {
            ArmorData armor = armors[i];
            if (armor == null)
                continue;

            int hp = i < hps.Count ? hps[i] : armor.maxHP;
            armor.currentHP = Mathf.Clamp(hp, 0, armor.maxHP);

            SpriteRenderer renderer = armor.armor.GetComponent<SpriteRenderer>();
            renderer.sprite = armor.currentHP <= 0 ? null : armor.GetCurrentAppearance();
        }
    }
}
