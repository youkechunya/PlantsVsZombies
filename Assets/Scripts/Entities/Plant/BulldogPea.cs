using System.Collections.Generic;
using UnityEngine;

public class BulldogPea : PeaShooter
{
    protected bool deploy;

    [SerializeField] protected GameObject lase;
    [SerializeField] protected List<BuffType> assistedBuff;
    protected BuffType currentAssistedBuff;

    protected bool mouseFocus;

    protected readonly int deployHash = Animator.StringToHash("Deploy");

    public override void Attack()
    {
        if (!deploy)
            base.Attack();
        else
        {
            GameObject lase = ObjectPool.Instance.GetFromPool(this.lase.name);
            if (lase != null)
                lase.GetComponent<BreakDefenseLaser>().Initialized(shootPoint.position, detectedRange, enemyLayer, row, false,
                    transform.right, gameObject, 0, null, currentAssistedBuff);
            Refresh();
        }
    }

    protected override void Update()
    {
        base.Update();

        if (!cursorFocus)
            return;

        UpdateLight(3f);
        if (Input.GetMouseButtonDown(0))
        {
            deploy = !deploy;
            animator.SetBool(deployHash, deploy);
            GameObject shining = ParticlePool.Instance.GetFromPool("Shining");
            shining.transform.position = transform.position;
            AudioManager.Instance.sfxPool.PlaySFX("prize");
            readyToShoot = false;
            shootCompleted = false;
            shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            Refresh();
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 2;
            currentAssistedBuff = assistedBuff[1];
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
            currentAssistedBuff = assistedBuff[0];
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
            currentAssistedBuff = assistedBuff[0];
        }
    }

}
