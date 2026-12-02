using UnityEngine;

public class BackupDancer : BaseZombie
{
    [SerializeField] private DancingZombie dancingZombie;
    public DancingZombie DancingZombie
    {
        get { return dancingZombie; }
        set
        {
            dancingZombie = value;

            if (dancingZombie == null || !dancingZombie.isActiveAndEnabled)
            {
                Pause = false;
                Vector3 transformRotate = transform.eulerAngles;
                if (CompareTag("Zombie"))
                {
                    transformRotate.y = 0;
                }
                else if (CompareTag("Plant"))
                {
                    transformRotate.y = 180;
                }
                transform.eulerAngles = transformRotate;
            }
        }
    }
    private int dancerIndex;
    public int DancerIndex
    {
        get { return dancerIndex; }
        set
        {
            dancerIndex = value;
        }
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        if (OnBewitched == null)
            OnBewitched += LostControl;
        animator.SetBool("Moving", true);
    }

    public override void ReturnToPool()
    {
        if (OnBewitched != null)
            OnBewitched -= LostControl;
        base.ReturnToPool();
    }

    protected override void UpdateWalking()
    {
        attacking = false;
        base.UpdateWalking();
        if (dancingZombie == null)
            return;

        Vector3 position = transform.position;
        switch (dancerIndex)
        {
            case 0:
                if (bewitched)
                {
                    if (transform.position.x > dancingZombie.transform.position.x - 1.1f)
                        position.x = dancingZombie.transform.position.x - 1.1f;
                }
                else
                {
                    if (transform.position.x < dancingZombie.transform.position.x - 1.1f)
                        position.x = dancingZombie.transform.position.x - 1.1f;
                }
                break;
            case 1:
                if (bewitched)
                {
                    if (transform.position.x > dancingZombie.transform.position.x + 1.1f)
                        position.x = dancingZombie.transform.position.x + 1.1f;
                }
                else
                {
                    if (transform.position.x < dancingZombie.transform.position.x + 1.1f)
                        position.x = dancingZombie.transform.position.x + 1.1f;
                }
                break;
            case 2:
                if (bewitched)
                {
                    if (transform.position.x > dancingZombie.transform.position.x)
                        position.x = dancingZombie.transform.position.x;
                }
                else
                {
                    if (transform.position.x < dancingZombie.transform.position.x)
                        position.x = dancingZombie.transform.position.x;
                }
                break;
            case 3:
                if (bewitched)
                {
                    if (transform.position.x > dancingZombie.transform.position.x)
                        position.x = dancingZombie.transform.position.x;
                }
                else
                {
                    if (transform.position.x < dancingZombie.transform.position.x)
                        position.x = dancingZombie.transform.position.x;
                }
                break;
        }
        transform.position = position;
    }

    protected override void UpdateAttacking()
    {
        attacking = true;
        base.UpdateAttacking();
    }

    protected override void Dead(GameObject attacker)
    {
        LostControl();
        base.Dead(attacker);
    }

    private void LostControl()
    {
        if (DancingZombie == null)
            return;
        if (!IsDead)
        {
            if (!DancingZombie.bewitched && !bewitched)
                return;
            if (DancingZombie.bewitched && bewitched)
                return;
        }
        DancingZombie.BackupDancerDead(DancerIndex);
        DancingZombie = null;
    }

    /// <summary>
    /// 伴舞自身旋转
    /// </summary>
    public void RotationMyself()
    {
        Vector3 transformRotate = transform.eulerAngles;
        transformRotate.y = (transformRotate.y + 180) % 360;
        transform.eulerAngles = transformRotate;
    }

    public void Dancing()
    {
        animator.SetBool("Dancing", true);
    }

    public void DancingCompleted()
    {
        animator.SetBool("Dancing", false);
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
