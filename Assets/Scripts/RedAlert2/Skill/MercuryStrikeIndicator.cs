using UnityEngine;

public class MercuryStrikeIndicator : BaseSkill
{
    [SerializeField] private GameObject mercuryStrike;

    protected override void SkillAction()
    {
        GameObject mercuryStrike = ObjectPool.Instance.GetFromPool(this.mercuryStrike.name);
        mercuryStrike.GetComponent<MercuryStrike>().enemyLayer = enemyLayer;
        mercuryStrike.transform.position = transform.position;
    }
}
