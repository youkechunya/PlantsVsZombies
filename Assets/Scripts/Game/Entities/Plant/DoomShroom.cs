using System.Collections.Generic;
using UnityEngine;

public class DoomShroom : CharredPlant
{
    [SerializeField] private Color doomColor;

    [SerializeField] private GameObject crater;
    [SerializeField] private GameObject radiationObj;

    [SerializeField] private Sprite[] craterSprites;
    [SerializeField] private Sprite[] craterFadingSprites;

    protected BaseShroom shroom;

    protected override void Awake()
    {
        base.Awake();
        shroom = GetComponent<BaseShroom>();
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        effectRows = new HashSet<int> { row, row + 1, row + 2, row - 1, row - 2 };
        explosionSound = "doomshroom";
    }

    public void PlaySound()
    {
        AudioManager.Instance.sfxPool.PlaySFX("reverse_explosion");
    }

    protected override void Boom()
    {
        base.Boom();
        CameraEvents.Instance.ColorScreen(doomColor);

        // 生成坑洞
        GameObject crater = ObjectPool.Instance.GetFromPool(this.crater.name);
        Vector3 targetPosition = transform.position;
        targetPosition.y -= 0.15f;
        crater.transform.position = targetPosition;
        Crater craterConfig = crater.GetComponent<Crater>();
        craterConfig.cellPosition = CellPosition;
        craterConfig.OriginSprite = craterSprites[(int)GridManager.Instance.GetCellType(CellPosition)];
        craterConfig.fadingSprite = craterFadingSprites[(int)GridManager.Instance.GetCellType(CellPosition)];

        if (Elite)
        {
            GameObject radiation = ObjectPool.Instance.GetFromPool(radiationObj.name);
            radiation.transform.position = transform.position;
        }

        // 对格子所有植物的伤害判定
        BasePlant basePlant = GridManager.Instance.GetAnyPlant(CellPosition);
        do
        {
            if (basePlant == null)
                break;
            if (basePlant.IsInvincible)
                break;
            if (basePlant.ForceProtecting)
                break;

            if (basePlant is CharredPlant || basePlant is IceShroom)
            {
                basePlant.InstantDead(gameObject);
            }
            else
            {
                basePlant.TakeDamage(gameObject, basePlant.Health, transform.position, DamageType.Physics);
            }
            basePlant = GridManager.Instance.GetAnyPlantExclude(CellPosition, this);
        } while (basePlant != null);
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GridManager.Instance.AddCrater(CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            explodeRange = 99f;
            return;
        }
        if (upgradeCount == 0)
        {
            explodeRange = baseExplodeRange;
        }
        else if (upgradeCount == 1)
        {
            explodeRange = 99f;
        }
    }

    protected override void Dead(GameObject attacker)
    {
        if (shroom.IsSleeping)
        {
            DirectDead();
            return;
        }
        base.Dead(attacker);
    }

    public override void InstantDead(GameObject attacker)
    {
        if (shroom.IsSleeping)
        {
            DirectDead();
        }
        else
            base.InstantDead(attacker);
    }

    protected void DirectDead()
    {
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
