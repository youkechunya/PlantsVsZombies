using System.Collections;
using UnityEngine;

public class HeavyAttackTracker : MonoBehaviour
{
    protected int heavyMaxStackCount = 48;
    protected float heavyResetDuration = 3f;
    public int attackCount = 0;
    protected Coroutine resetCoroutine;
    // 重型子弹事件
    public void AttackEvent()
    {
        if (resetCoroutine != null)
            StopCoroutine(resetCoroutine);
        resetCoroutine = StartCoroutine(ResetDamage());
        if (attackCount < heavyMaxStackCount)
            attackCount++;
    }

    protected IEnumerator ResetDamage()
    {
        yield return new WaitForSeconds(heavyResetDuration);
        attackCount = 0;
    }
}
