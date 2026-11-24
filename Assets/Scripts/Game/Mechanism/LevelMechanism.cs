using UnityEngine;

public abstract class LevelMechanism : MonoBehaviour
{
    [Header("是否为关卡初始机制")]
    [SerializeField] protected bool originActive;

    [Header("机制出现的波次")]
    [SerializeField] protected int changeWave;

    private void Start()
    {
        if (originActive)
            MechanismEvent();
        else
            ZombieSpawner.Instance.OnWaveChanged += ArrivalWave;
    }

    private void OnDisable()
    {
        if (!originActive)
            ZombieSpawner.Instance.OnWaveChanged -= ArrivalWave;
    }

    protected abstract void MechanismEvent();

    protected void ArrivalWave()
    {
        if (ZombieSpawner.Instance.Wave == changeWave)
        {
            MechanismEvent();
            ZombieSpawner.Instance.OnWaveChanged -= ArrivalWave;
        }
    }
}
