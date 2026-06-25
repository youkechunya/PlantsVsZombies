using System.Collections;
using UnityEngine;

public class EliteReverseTeam : BaseSkill
{
    private readonly float effectDuration = 30f;

    protected override void Initialized()
    {
        place = true;
        LevelManager.Instance.selectedSeed = false;
        SunManager.Instance.Sun -= cost;
        SkillAction();
    }

    protected override void SkillAction()
    {
        StartCoroutine(Effect());
    }

    private IEnumerator Effect()
    {
        LevelManager.Instance.eliteReverseTeamEffect = true;
        yield return new WaitForSeconds(effectDuration);
        LevelManager.Instance.eliteReverseTeamEffect = false;
        if (seed == null)
        {
            Debug.LogError("Seed 变量缺失！！！");
        }
        // 更新种子脚本中生成植物的参数
        seed.isSpawning = false;
        // 使种子开始冷却
        seed.StartCooldown();
        seed.FinishSelected();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void OnDisable()
    {

    }

    protected override void Cancel() { }
}
