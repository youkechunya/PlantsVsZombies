using UnityEngine;

public class BaseShroom : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private bool isSleeping;

    BasePlant basePlant;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        basePlant = GetComponent<BasePlant>();
    }

    private void OnEnable()
    {
        if (LevelManager.Instance.levelConfig.mapConfig.spawnSun)
        {
            animator.SetBool("Sleep", true);
            isSleeping = true;
            basePlant.IsInvincible = false;
        }
    }

    public bool IsSleeping => isSleeping;

    public void WakeUp()
    {
        isSleeping = false;
        animator.SetBool("Sleep", false);
        if (basePlant != null && basePlant is CharredPlant)
            basePlant.IsInvincible = true;
    }

    /// <summary>
    /// 读档恢复睡眠状态
    /// </summary>
    public void RestoreSleep(bool sleeping)
    {
        isSleeping = sleeping;
        animator.SetBool("Sleep", sleeping);

        if (sleeping)
        {
            if (basePlant != null)
                basePlant.IsInvincible = false;
        }
        else if (basePlant != null && basePlant is CharredPlant)
        {
            basePlant.IsInvincible = true;
        }
    }
}
