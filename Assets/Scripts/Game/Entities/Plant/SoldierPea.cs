using UnityEngine;
using UnityEngine.InputSystem;

public class SoldierPea : StraightShotPlant
{
    [SerializeField] protected GameObject sandbag;

    protected bool mouseFocus;

    protected bool deploy;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        deploy = false;
        movable = true;
        sandbag.SetActive(deploy);
    }

    protected override void Update()
    {
        base.Update();

        if (deploy)
            return;

        if (!PointerOnSelf)
            return;

        if (InputManager.Instance.CurrentInputState != InputState.Default)
            return;

        UpdateLight(3f);
        if (PointerInput.PressedThisFrame)
        {
            deploy = true;
            movable = false;
            sandbag.SetActive(deploy);
            masterSpeed.AddModifier(new AttributeModifier(1.25f, ModifierType.Mutiple, gameObject));
            UpdateSpeed();
            GameObject shining = ObjectPool.Instance.GetFromPool("Shining");
            shining.transform.position = transform.position;
            AudioManager.Instance.sfxPool.PlaySFX("prize");
            RestoreLight();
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
