using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/SporeInfection")]
public class SporeInfection : BuffEffectAsset
{
    public GameObject puffShroom;

    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new SporeInfectionUpdater()
        {
            puffShroom = puffShroom,
        };
    }

    private class SporeInfectionUpdater : IBuffEffect
    {
        public GameObject puffShroom;
        public BaseCharacter target;

        public void OnAdd(BaseBuff buff)
        {
            target = buff.target;
            target.OnDeath += SpawnShroom;
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {
            if (target != null)
                target.OnDeath -= SpawnShroom;
            target = null;
        }

        public void OnTick(BaseBuff buff)
        {

        }

        private void SpawnShroom()
        {
            if (target == null)
                return;
            Vector3Int cellPosition = GridManager.grid.WorldToCell(target.mainPoint.transform.position);
            if (GridManager.Instance.PlantPlaceable(puffShroom.GetComponent<BasePlant>(), cellPosition, true))
            {
                GameObject puffShroom = ObjectPool.Instance.GetFromPool(this.puffShroom.name);
                Util.DirectPlacement(puffShroom, LevelManager.Instance.levelConfig, cellPosition);
            }
        }
    }
}
