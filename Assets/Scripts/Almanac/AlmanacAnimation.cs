using UnityEngine;

public class AlmanacAnimation : MonoBehaviour
{
    Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        // 查看 Animator 里是否有 almanac 参数
        if (Util.HasParameter(anim, "Almanac"))
            anim.SetTrigger("Almanac");
        else
        {
            if (LayerMask.LayerToName(gameObject.layer) == "Plant")
                anim.SetTrigger("Idle");
            else
            {
                anim.SetBool("Moving", false);
            }
        }
    }
}
