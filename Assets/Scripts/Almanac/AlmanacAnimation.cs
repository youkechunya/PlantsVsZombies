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
        if (HasParameter("Almanac"))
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

    /// <summary>
    /// 查看当前物体动画机里是否含有所需参数
    /// </summary>
    /// <param name="paramName"></param>
    /// <returns></returns>
    private bool HasParameter(string paramName)
    {
        // 从动画机中含有的所有参数中查找
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName)
                return true;
        }
        return false;
    }
}
