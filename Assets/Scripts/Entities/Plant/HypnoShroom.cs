using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class HypnoShroom : BasePlant
{
    private BaseShroom shroom;
    [SerializeField] private GameObject[] zombies;

    protected Coroutine eliteCoroutine;

    protected float spawnTime = 15f;
    protected float currentTime = 0f;

    protected override void Awake()
    {
        base.Awake();
        shroom = GetComponent<BaseShroom>();
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        if (!Elite || Pause || shroom.IsSleeping)
            return;

        currentTime -= Time.deltaTime;
        if (currentTime > 0)
            return;

        int random = Random.Range(0, zombies.Length);
        int randomRank = Random.Range(2, 4);
        GameObject zombie = ObjectPool.Instance.GetFromPool(zombies[random].name);
        BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
        zombieConfig.UpdateSortingLayer();
        zombieConfig.WaitingStart = false;
        zombieConfig.row = row;
        zombieConfig.OriginRank = randomRank;
        zombieConfig.Bewitched = true;
        zombie.transform.position = transform.position + new Vector3(0, -0.12f);
        currentTime = spawnTime;
    }

    protected override void OnHealthChanged(GameObject attacker)
    {
        base.OnHealthChanged(attacker);

        if (shroom.IsSleeping)
            return;

        if (attacker == null)
            return;

        if (attacker.GetComponent<BaseZombie>() == null)
            return;

        if (attacker.GetComponent<BaseCharacter>().Bewitched)
            return;

        AudioManager.Instance.sfxPool.PlaySFX("mindcontrolled");
        BaseCharacter attackerCharacter = attacker.GetComponent<BaseCharacter>();
        attackerCharacter.Bewitched = true;
        attackerCharacter.Health = (int)attackerCharacter.maxHealth.GetValue();
        attacker.transform.position = new Vector3(attacker.transform.position.x - 0.6f, attacker.transform.position.y);
        VeterancySystem attackerVeterancySystem = attacker.GetComponent<VeterancySystem>();
        if (attackerVeterancySystem.Rank <= veterancySystem.Rank)
        {
            attackerVeterancySystem.Rank = veterancySystem.Rank + 1;
        }
        attacker.GetComponent<BaseZombie>().DeadInWaveInfluence();
    }
}
