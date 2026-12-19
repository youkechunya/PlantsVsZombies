using System.Collections.Generic;
using UnityEngine;

public class StarProjectile : BaseBullet
{
    private SpriteRenderer spriteRenderer;
    [SerializeField] private StarType starType;
    public StarType StarType
    {
        get { return starType; }
        set
        {
            starType = value;
            switch (starType)
            {
                case StarType.Normal:
                    spriteRenderer.color = Color.white;
                    break;
                case StarType.Snow:
                    spriteRenderer.color = Color.blue;
                    break;
                case StarType.Fire:
                    spriteRenderer.color = Color.red + Color.yellow;
                    break;
                case StarType.Poison:
                    spriteRenderer.color = Color.green;
                    break;
                case StarType.PinkFire:
                    spriteRenderer.color = Color.red + Color.blue;
                    break;
                case StarType.Fragile:
                    spriteRenderer.color = new(0.46f, 0.27f, 0, 1);
                    break;
                case StarType.Fear:
                    spriteRenderer.color = Color.black;
                    break;
            }
        }
    }

    private int attackCount = 0;
    private readonly HashSet<BaseCharacter> attackList = new();

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        attackCount = 0;
        attackList.Clear();
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        int damage = DamageCalculator(beHitObject);
        switch (StarType)
        {
            case StarType.Normal:
                beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
                break;
            case StarType.Snow:
                beHitObject.buffManager.AddBuff(BuffType.Cold, Shooter.GetComponent<BaseCharacter>());
                beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
                break;
            case StarType.Fire:
                beHitObject.TakeDamage(shooter, damage * 2, transform.position, DamageType.Physics);
                break;
            case StarType.Poison:
                beHitObject.buffManager.AddBuff(BuffType.Poison, Shooter.GetComponent<BaseCharacter>());
                beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
                break;
            case StarType.PinkFire:
                if (attackList.Contains(beHitObject))
                    return;
                attackList.Add(beHitObject);
                GameObject hitParticle = ObjectPool.Instance.GetFromPool(this.hitParticle.name);
                if (hitParticle != null)
                    hitParticle.transform.position = transform.position;
                else
                {
                    hitParticle = ObjectPool.Instance.GetFromPool(this.hitParticle.name);
                    hitParticle.transform.position = transform.position;
                }
                hitParticle.transform.localScale = Vector3.one * hitParticleScale;
                int randomSound = Random.Range(0, soundClips.Length);
                AudioManager.Instance.sfxPool.PlaySFX(soundClips[randomSound].name);
                beHitObject.TakeDamage(shooter, damage * 3, transform.position, DamageType.Penetrate);
                attackCount++;
                if (attackCount < 5)
                    return;
                GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
                break;
            case StarType.Fragile:
                beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
                beHitObject.buffManager.AddBuff(BuffType.Fragile, Shooter.GetComponent<BaseCharacter>());
                break;
            case StarType.Fear:
                beHitObject.buffManager.AddBuff(BuffType.MiddleFear, Shooter.GetComponent<BaseCharacter>());
                beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
                break;
        }
        HitSpecialEffect(beHitObject);
        if (starType != StarType.PinkFire)
            GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }
}
