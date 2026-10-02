using UnityEngine;

public class LightPrism : PeaShooter
{
    [SerializeField] protected GameObject lase;

    protected int damage = 40;

    protected override void AttackableInitialized()
    {

    }

    public override void Attack()
    {
        GameObject lase = ObjectPool.Instance.GetFromPool(this.lase.name);
        lase.GetComponent<Laser>().Initialized(shootPoint.position, detectedRange, enemyLayer, row, false, transform.right, gameObject, elite, damage);
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        currentShootCount++;
        // 刷新冷却时间
        if (currentShootCount == ShootCount)
        {
            Refresh();
        }
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        damage = (int)(1.4f * damage);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {

            return;
        }
        if (upgradeCount == 0)
        {

        }
        else if (upgradeCount == 1)
        {

        }
    }
}
