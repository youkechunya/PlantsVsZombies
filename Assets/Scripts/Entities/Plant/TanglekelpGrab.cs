using DG.Tweening;
using UnityEngine;

public class TanglekelpGrab : MonoBehaviour
{
    private GameObject target;
    public GameObject Target
    {
        get { return target; }
        set
        {
            target = value;
        }
    }
    public Tanglekelp spawner;

    public void Grab()
    {
        transform.DOMove(spawner.transform.position, 1f);
        Vector3 offset = new(0.6f, -0.3f);
        switch (Target.GetComponent<BaseZombie>())
        {
            case SnorkelZombie:
                offset = new Vector3(0.4f, 0.6f);
                break;
            case DolphinriderZombie:
                if (Target.GetComponent<DolphinriderZombie>().isJump)
                    offset = new Vector3(2.1f, 0.6f);
                else
                    offset = new Vector3(0.7f, 0.6f);
                break;
        }
        Target.transform.DOMove(spawner.transform.position + offset, 1f).OnComplete(() =>
        {
            if (spawner.Elite)
                spawner.EliteSpawn();
            Target.GetComponent<BaseZombie>().InstantDead();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
            float random = Random.Range(0.0f, 100.0f);
            if (random < spawner.alivePercent)
                spawner.ResetState();
            else
                spawner.ReturnToPool();
        });
    }
}
