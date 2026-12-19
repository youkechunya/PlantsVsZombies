using UnityEngine;

public class HeavyAttackTracker : MonoBehaviour
{
    protected int heavyMaxStackCount = 28;
    protected float heavyResetDuration = 3f;
    public int attackCount = 0;

    private float _resetTimer;
    private bool _isTiming;

    public void AttackEvent()
    {
        _resetTimer = heavyResetDuration;
        _isTiming = true;

        if (attackCount < heavyMaxStackCount)
            attackCount++;
    }

    private void Update()
    {
        if (!_isTiming) return;

        _resetTimer -= Time.deltaTime;
        if (_resetTimer <= 0f)
        {
            attackCount = 0;
            _isTiming = false;
        }
    }
}
