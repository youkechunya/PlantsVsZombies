using System.Collections;
using UnityEngine;

public class EliteReverseTeam : BaseSkill
{
    private readonly float effectDuration = 30f;

    private Coroutine effectCoroutine;

    protected override void Initialized()
    {
        place = true;
        SunManager.Instance.Sun -= cost;
        SkillAction();
    }

    protected override void SkillAction()
    {
        if (effectCoroutine != null)
            StopCoroutine(effectCoroutine);
        effectCoroutine = StartCoroutine(Effect());
    }

    private IEnumerator Effect()
    {
        seed.StartCooldown();
        seed.FinishSelected();
        LevelManager.Instance.selectedSeed = false;

        LevelManager.Instance.eliteReverseTeamEffect = true;
        yield return new WaitForSeconds(effectDuration);
        LevelManager.Instance.eliteReverseTeamEffect = false;

        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void OnDisable()
    {
        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
            effectCoroutine = null;
        }
        LevelManager.Instance.eliteReverseTeamEffect = false;
        LevelManager.Instance.selectedSeed = false;
    }

    protected override void Cancel() { }
}
