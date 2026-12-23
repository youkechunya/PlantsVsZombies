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

    protected override void UpdateIdle() { }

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
        zombie.DeadInWaveInfluence();
    }
}
