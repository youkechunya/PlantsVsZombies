using DG.Tweening;
using UnityEngine;

public class Gravebuster : BasePlant
{
    private bool chomping;

    [SerializeField] private GameObject[] zombies;

    [SerializeField] private ParticleSystem chompRock;
    [SerializeField] private ParticleSystem rock;
    [SerializeField] private ParticleSystem dirt;

    [SerializeField] protected Tombstone tombstone;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        chomping = false;
        tombstone = null;
    }

    protected override void ChangeCellEvent()
    {
        base.ChangeCellEvent();
        tombstone = GridManager.Instance.GetTombstone(CellPosition);
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        if (!chomping)
        {
            chomping = true;
            if (tombstone != null)
            {
                transform.position = new Vector3(tombstone.transform.position.x, tombstone.transform.position.y + 0.5f);
                transform.DOMoveY(tombstone.transform.position.y + 0.1f, 4f).SetLink(gameObject);
                tombstone.Chomp(4f);
            }
            else
            {
                transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f);
                transform.DOMoveY(transform.position.y + 0.1f, 4f).SetLink(gameObject);
            }
            chompRock.Play();
            AudioManager.Instance.sfxPool.PlaySFX("gravebusterchomp");
        }
    }

    protected override void DeadEvent(GameObject attacker)
    {
        if (tombstone != null)
        {
            tombstone.ResetMask();
        }
        base.DeadEvent(attacker);
    }

    public void ClearCompleted()
    {
        chompRock.Stop();
        GameObject dirt = ObjectPool.Instance.GetFromPool("Dirt");
        GameObject rock = ObjectPool.Instance.GetFromPool("Rock");
        dirt.transform.position = transform.position + new Vector3(0, -0.1f, 0);
        rock.transform.position = transform.position + new Vector3(0, -0.1f, 0);
        if (tombstone != null && tombstone.gameObject.activeSelf)
        {
            GameEvents.OnReturnToPool(tombstone.name, tombstone.gameObject);
            SpawnZombie();
            GridManager.Instance.RemoveTombstone(CellPosition);
        }
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public void SpawnZombie()
    {
        int random = Random.Range(0, zombies.Length);
        GameObject zombie = ObjectPool.Instance.GetFromPool(zombies[random].name);
        Vector3 spawnPoint = transform.position;
        spawnPoint += new Vector3(0f, -0.3f);
        BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
        zombieConfig.WaitingStart = false;
        zombieConfig.OriginRank = veterancySystem.Rank;
        zombieConfig.buffManager.AddBuff(BuffType.Bewitched, this);
        zombieConfig.Row = Row;
        zombie.transform.position = spawnPoint;
        zombieConfig.UpdateSortingLayer();
    }
}
