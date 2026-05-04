using UnityEngine;

public class Caltrop : BasePlant
{
    private Vector2 boxSize = new(0.6f, 0.3f);
    private Vector3 offset = new(0, 0.2f, 0);
    private readonly float upDistance = 0.2f;
    protected int baseDamage = 20;
    protected int damage;

    protected override void OnEnable()
    {
        base.OnEnable();
        damage = baseDamage;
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

    public void Attack()
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(transform.position + offset, boxSize, 0, transform.up, upDistance, enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.collider.TryGetComponent(out BaseCharacter character))
                character.TakeDamage(gameObject, damage, transform.position, false, true);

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
        damage = (int)(damage * 1.5f);
    }
}
