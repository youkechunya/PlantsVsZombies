using UnityEngine;

public class RegularTombstone : BaseConstruction
{
    [SerializeField] protected ParticleSystem dirtRise;

    public void StopParticle() => dirtRise.Stop();
}
