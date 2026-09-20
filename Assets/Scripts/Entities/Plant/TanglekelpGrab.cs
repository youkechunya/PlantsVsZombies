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
        if (spawner.Elite)
            spawner.EliteSpawn();
        GameObject splash = ObjectPool.Instance.GetFromPool("Splash");
        splash.transform.position = transform.position + new Vector3(-0.12f, 0.25f);
        Target.GetComponent<BaseZombie>().InstantDead(gameObject);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
        float random = Random.Range(0.0f, 100.0f);
        if (random < spawner.alivePercent)
            spawner.ResetState();
        else
            spawner.ReturnToPool();
    }
}
