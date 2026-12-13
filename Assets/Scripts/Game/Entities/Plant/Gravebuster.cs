using DG.Tweening;
using UnityEngine;

public class Gravebuster : BasePlant
{
    private bool chomping;

    [SerializeField] private GameObject[] zombies;

    [SerializeField] private ParticleSystem chompRock;
    [SerializeField] private ParticleSystem rock;
    [SerializeField] private ParticleSystem dirt;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        chomping = false;
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        if (!chomping)
        {
            chomping = true;
            transform.position = new Vector3(transform.position.x, transform.position.y + 0.2f);
            transform.DOMoveY(transform.position.y - 0.2f, 4f).SetLink(gameObject);
            chompRock.Play();
            AudioManager.Instance.sfxPool.PlaySFX("gravebusterchomp");
        }
    }

    public void ClearCompleted()
    {
        chompRock.Stop();
        GameObject dirt = ObjectPool.Instance.GetFromPool("Dirt");
        GameObject rock = ObjectPool.Instance.GetFromPool("Rock");
        dirt.transform.position = transform.position + new Vector3(0, -0.1f, 0);
        rock.transform.position = transform.position + new Vector3(0, -0.1f, 0);
        SpawnZombie();
        Tombstone tombstone = GridManager.Instance.GetTombstone(CellPosition);
        if (tombstone != null && tombstone.gameObject.activeSelf)
            GameEvents.OnReturnToPool(tombstone.name, tombstone.gameObject);
        GridManager.Instance.RemoveTombstone(CellPosition);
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
