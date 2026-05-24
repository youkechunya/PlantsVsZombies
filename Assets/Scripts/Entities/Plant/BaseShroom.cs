using UnityEngine;

public class BaseShroom : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private Sprite closeEyes;
    [SerializeField] private SpriteRenderer eyes;
    [SerializeField] private bool isSleeping;

    BasePlant basePlant;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        basePlant = GetComponent<BasePlant>();
    }

    private void OnEnable()
    {
        if (LevelManager.Instance.environmentIndex == 0)
        {
            // 没有眼睛图像说明是由动画控制睡觉
            if (eyes == null)
            {
                animator.SetBool("Sleep", true);
                isSleeping = true;
            }
            else
            {
                eyes.sprite = closeEyes;
                eyes.gameObject.SetActive(true);
                isSleeping = true;
            }
            basePlant.IsInvincible = false;
        }
    }

    public bool IsSleeping => isSleeping;

    public void Sleep()
    {
        isSleeping = true;
        eyes.gameObject.SetActive(true);
    }

    public void WakeUp()
    {
        isSleeping = false;
        eyes.gameObject.SetActive(false);
        if (basePlant != null && basePlant is CharredPlant)
            basePlant.IsInvincible = true;
    }
}
