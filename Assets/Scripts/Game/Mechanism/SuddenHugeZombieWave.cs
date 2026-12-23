using UnityEngine;

public class SuddenHugeZombieWave : LevelMechanism
{
    [Header("骤增的倍率")]
    [SerializeField] protected int magnification;

    protected override void MechanismEvent()
    {
        FindAnyObjectByType<ZombieSpawner>().spawnMagnification *= 3f;
    }
}
