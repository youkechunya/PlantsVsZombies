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
        {
            anim.SetTrigger("Almanac");
        }
        else
        {
            if (Util.HasParameter(anim, "Idle"))
            {
                anim.SetTrigger("Idle");
            }
            if (LayerMask.LayerToName(gameObject.layer) == "Plant")
                return;
            if (Util.GetParameterType(anim, "Moving") == AnimatorControllerParameterType.Bool)
                anim.SetBool("Moving", false);
        }
    }
}
