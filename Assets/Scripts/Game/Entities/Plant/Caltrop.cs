using UnityEngine;

public class Caltrop : BasePlant, IAttackableCharacter
{
    protected Vector2 boxSize = new(0.6f, 0.3f);
    protected Vector3 offset = new(0, 0.2f, 0);
    protected readonly float upDistance = 0.2f;

    protected int baseDamage = 20;

    [field: SerializeField]
    public DamageModifier DamageModifier { get; set; }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        attack.baseValue = baseDamage;
    }

    protected override void UpdateAction()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position + offset, boxSize, 0, transform.up, upDistance, enemyLayer);

        if (hit.collider == null)
        {
            ChangeState(PlantState.Idle);
            return;
        }
    }

    protected override void UpdateIdle()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position + offset, boxSize, 0, transform.up, upDistance, enemyLayer);

        if (hit.collider == null)
            return;

        ChangeState(PlantState.Action);
    }

    public virtual void Attack()
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(transform.position + offset, boxSize, 0, transform.up, upDistance, enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.collider.TryGetComponent(out BaseCharacter character))
                character.TakeDamage(gameObject, (int)attack.GetValue(), transform.position, DamageType.Penetrate);

            if (!Elite)
                continue;

            float random = Random.Range(0.0f, 100.0f);
            if (random < 20)
            {
                GameObject pow = ObjectPool.Instance.GetFromPool("Pow");
                pow.transform.position = hit.collider.transform.position;
                hit.collider.transform.position += new Vector3(0.5f, 0);
                AudioManager.Instance.sfxPool.PlaySFX("bonk");
            }
        }
    }

    protected override void ProperityUpgrade()
    {
        attack.AddModifier(new AttributeModifier(1.5f, ModifierType.Mutiple, null));
    }
}
