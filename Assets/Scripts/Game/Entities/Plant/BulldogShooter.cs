using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BulldogShooter : StraightShotPlant
{
    protected bool deploy;

    [SerializeField] protected GameObject lase;
    [SerializeField] protected List<BuffType> assistedBuff;
    protected BuffType currentAssistedBuff;

    protected bool mouseFocus;

    protected readonly int deployHash = Animator.StringToHash("Deploy");

    protected override void SpawnProjectile()
    {
        if (!deploy)
            base.SpawnProjectile();
        else
        {
            GameObject lase = ObjectPool.Instance.GetFromPool(this.lase.name);
            if (lase != null)
                lase.GetComponent<BuffLaser>().Initialized(shootPoint.position, detectedRange, enemyLayer, row, false,
                    transform.right, gameObject, 0, null, currentAssistedBuff, 1f);
            Refresh();
        }
    }

    protected override void Update()
    {
        base.Update();

        if (!PointerOnSelf)
            return;

        UpdateLight(3f);
        if (PointerInput.PressedThisFrame)
        {
            deploy = !deploy;
            animator.SetBool(deployHash, deploy);
            GameObject shining = ObjectPool.Instance.GetFromPool("Shining");
            shining.transform.position = transform.position;
            AudioManager.Instance.sfxPool.PlaySFX("prize");
            ReadyToShoot = false;
            ShootCompleted = false;
            ShootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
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
