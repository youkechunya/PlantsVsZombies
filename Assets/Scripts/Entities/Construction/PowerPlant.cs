using UnityEngine;

public class PowerPlant : BaseConstruction
{
    private readonly int power = 200;
    private int remainPower;

    protected override void Initialized()
    {
        if (!objectPoolInitialized)
            return;

        base.Initialized();
        remainPower = power;
        PowerManager.Instance.AddPower(remainPower);
    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        base.TakeDamage(attacker, damage, hitPoint, damageType);
        if (remainPower <= power / 2)
            return;

        float percent = (float)Health / (float)maxHealth.GetValue();
        int finalPower = (int)(power * percent);
        finalPower = Mathf.Max(finalPower, power / 2);
        int subtractPower = Mathf.Abs(remainPower - finalPower);
        remainPower = finalPower;
        PowerManager.Instance.SubtractPower(subtractPower);
    }

    protected override void Dead(GameObject attacker)
    {
        PowerManager.Instance.SubtractPower(remainPower);
        base.Dead(attacker);
    }

    protected override void StructureSoldAnimation()
    {
        PowerManager.Instance.SubtractPower(remainPower);
        base.StructureSoldAnimation();
    }
}
