using UnityEngine;

public class SoldierPea : StraightShotPlant
{
    [SerializeField] protected GameObject sandbag;

    protected bool mouseFocus;

    protected bool deploy;

    protected override void Initialized()
    {
        deploy = false;
        movable = true;
        sandbag.SetActive(deploy);
        base.Initialized();
    }

    protected override void Update()
    {
        base.Update();

        if (deploy)
            return;

        if (!cursorFocus)
            return;

        UpdateLight(3f);
        if (Input.GetMouseButtonDown(0))
        {
            deploy = true;
            movable = false;
            sandbag.SetActive(deploy);
            masterSpeed.AddModifier(new AttributeModifier(1.25f, ModifierType.Mutiple, gameObject));
            UpdateSpeed();
            GameObject shining = ParticlePool.Instance.GetFromPool("Shining");
            shining.transform.position = transform.position;
            AudioManager.Instance.sfxPool.PlaySFX("prize");
            UpdateLight(1f);
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 2;
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
        }
    }

}
