using UnityEngine;

public class MercuryStrikeIndicator : BaseSkill
{
    [SerializeField] private GameObject mercuryStrike;

    protected override void SkillAction()
    {
        GameObject mercuryStrike = ObjectPool.Instance.GetFromPool(this.mercuryStrike.name);
        mercuryStrike.GetComponent<MercuryStrike>().Initialized(null, enemyLayer);
        mercuryStrike.transform.position = transform.position;
    }
}
