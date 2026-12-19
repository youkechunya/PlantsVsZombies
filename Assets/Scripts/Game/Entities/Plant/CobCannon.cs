using UnityEngine;
using UnityEngine.InputSystem;

public class CobCannon : BasePlant, IAttackableCharacter
{
    /// <summary>
    /// 装填间隔
    /// </summary>
    protected float loadingDuration = 34.75f;
    protected float currentTime = 0;
    /// <summary>
    /// 是否已经装填
    /// </summary>
    protected bool loaded;

    [SerializeField] protected GameObject shootPoint;

    [SerializeField] protected GameObject targetPrefab;
    protected GameObject targetObj;

    [SerializeField] protected GameObject cobPrefab;
    protected Vector3 targetPosition;

    protected float explosionRange = 1.1f;

    [field: SerializeField]
    public DamageModifier DamageModifier { get; set; }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        currentTime = 6.25f;
    }

    protected override void Update()
    {
        base.Update();

        if (InputManager.Instance.CurrentInputState != InputState.Default)
            return;

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            CancelTarget();

        TryPickTarget();
    }

    // 按下的那一帧直接查指针有没有点在自己身上。
    private void TryPickTarget()
    {
        if (targetObj != null || !loaded)
            return;

        if (!PointerInput.PressedThisFrame)
            return;

        if (!PointerInput.IsPointerOver(transform))
            return;

        targetObj = ObjectPool.Instance.GetFromPool(targetPrefab.name);
        targetObj.GetComponent<CobCannonTarget>().cobCannon = this;
    }

    public void CancelTarget()
    {
        if (targetObj == null)
            return;

        GameEvents.OnReturnToPool(targetObj.name, targetObj);
        targetObj = null;
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {
        if (loaded)
            return;
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        loaded = true;
        animator.SetBool("Loading", true);
    }

    protected void Shoot()
    {
        GameObject cob = ObjectPool.Instance.GetFromPool(cobPrefab.name);
        cob.GetComponent<Cob>().Initialized(shootPoint.transform.position, targetPosition, enemyLayer, gameObject, false, explosionRange);
        AudioManager.Instance.sfxPool.PlaySFX("coblaunch");
        ChangeState(PlantState.Idle);
        currentTime = loadingDuration;
        loaded = false;
        animator.SetBool("Loading", false);
        if (elite)
        {
            float random = Random.Range(0.0f, 100.0f);
            if (random <= 30f)
            {
                currentTime = 0.3f;
            }
        }
    }

    public void Action(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
        targetObj = null;
        ChangeState(PlantState.Action);
    }

    protected override void ProperityUpgrade()
    {
        loadingDuration *= 0.8f;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            explosionRange = 2.8f;
            return;
        }
        if (upgradeCount == 0)
        {
            explosionRange = 1.1f;
        }
        else if (upgradeCount == 1)
        {
            explosionRange = 2.8f;
        }
    }
}
