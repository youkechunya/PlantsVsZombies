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

            if (dancingZombie == null)
            {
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
            //switch (value)
            //{
            //    case 0:
            //        offset = new Vector3(-1f, 0);
            //        break;
            //    case 1:
            //        offset = new Vector3(1f, 0);
            //        break;
            //    case 2:
            //        offset = new Vector3(0, 1f);
            //        break;
            //    case 3:
            //        offset = new Vector3(0, -1f);
            //        break;
            //}
        }
    }
    //private Vector3 offset;

    protected override void Initialized()
    {
        base.Initialized();
        if (OnBewitched == null)
            OnBewitched += LostControl;
        animator.SetBool("Moving", true);
    }

    //protected override void Update()
    //{
    //    if (DancingZombie != null)
    //    {
    //        transform.position = DancingZombie.transform.position + offset;
    //    }

    //    base.Update();
    //}

    protected override void OnDisable()
    {
        if (OnBewitched != null)
            OnBewitched -= LostControl;
        base.OnDisable();
    }

    protected override void UpdateWalking()
    {
        attacking = false;
        base.UpdateWalking();
    }

    protected override void UpdateAttacking()
    {
        attacking = true;
        base.UpdateAttacking();
    }

    protected override void Dead(GameObject attacker)
    {
        base.Dead(attacker);
        LostControl();
    }

    private void LostControl()
    {
        if (DancingZombie == null)
            return;
        if (!IsDead)
        {
            if (!DancingZombie.Bewitched && !Bewitched)
                return;
            if (DancingZombie.Bewitched && Bewitched)
                return;
        }
        DancingZombie.BackupDancerDead(DancerIndex);
        DancingZombie = null;
    }

    /// <summary>
    /// °éÎè×ÔÉíÐý×ª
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
