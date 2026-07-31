using UnityEngine;

public class Imitater : BasePlant
{
    [SerializeField] protected GameObject imitateParticle;

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Action", true);
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    protected void Imitate()
    {
        GameObject particle = ParticlePool.Instance.GetFromPool(imitateParticle.name);
        particle.transform.position = transform.position;
        BasePlant plant = GridManager.Instance.GetBoxMainPlant(cellPosition);
        if (plant == null)
            plant = this;
        else if (plant.plantType.HasFlag(PlantType.BaseRequired))
            plant = this;
        GameObject newSeed = LevelManager.Instance.InitialDisposableSeed(plant.seedData, plant.GetRank(), false);
        newSeed.transform.position = transform.position;
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
