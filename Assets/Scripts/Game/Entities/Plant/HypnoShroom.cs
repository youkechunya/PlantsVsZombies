using UnityEngine;

public class HypnoShroom : BasePlant
{
    private BaseShroom shroom;
    [SerializeField] private GameObject[] zombies;

    protected Coroutine eliteCoroutine;

    protected float spawnTime = 60f;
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
        zombieConfig.Row = Row;
        zombieConfig.OriginRank = randomRank;
        zombie.transform.position = transform.position + new Vector3(0, -0.12f);
        currentTime = spawnTime;
        zombieConfig.buffManager.AddBuff(BuffType.Bewitched, this);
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

        if (attacker.GetComponent<BaseCharacter>().bewitched)
            return;

        AudioManager.Instance.sfxPool.PlaySFX("floop");
        AudioManager.Instance.sfxPool.PlaySFX("mindcontrolled");
        BaseZombie zombie = attacker.GetComponent<BaseZombie>();
        zombie.Health = (int)zombie.maxHealth.GetValue();
        zombie.buffManager.AddBuff(BuffType.Bewitched, this);
        attacker.transform.position = new Vector3(attacker.transform.position.x - 0.8f, attacker.transform.position.y);
        VeterancySystem attackerVeterancySystem = attacker.GetComponent<VeterancySystem>();
        if (attackerVeterancySystem.Rank <= veterancySystem.Rank)
        {
            attackerVeterancySystem.Rank = veterancySystem.Rank + 1;
        }
        zombie.DeadInWaveInfluence();
    }
}
