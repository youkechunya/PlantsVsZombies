using UnityEngine;

public class LightPrism : PeaShooter
{
    [SerializeField] protected GameObject lase;

    protected int damage = 40;

    protected int scatteringTimes = 1;

    protected override void AttackableInitialized()
    {

    }

    public override void Attack()
    {
        GameObject lase = ObjectPool.Instance.GetFromPool(this.lase.name);
        lase.GetComponent<Laser>().Initialized(shootPoint.position, detectedRange, enemyLayer, row, false, transform.right, gameObject, damage, null, scatteringTimes);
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
            scatteringTimes = 5;
            return;
        }
        if (upgradeCount == 0)
        {
            scatteringTimes = 1;
        }
        else if (upgradeCount == 1)
        {
            scatteringTimes = 2;
        }
    }
}
