using UnityEngine;

public class ForceShield : BaseSkill
{
    protected float protectedRange = 1.4f;
    protected float protectingDuration = 10f;

    [SerializeField] private GameObject specialEffect;

    protected override void SkillAction()
    {
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, protectedRange, playerLayer);
        foreach (Collider2D coll in colls)
        {
            if (coll.TryGetComponent(out BaseCharacter character))
            {
                character.ForceShield(protectingDuration);
            }
        }
        if (specialEffect != null)
        {
            GameObject forceShield = ObjectPool.Instance.GetFromPool(specialEffect.name);
            forceShield.transform.position = transform.position;
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
