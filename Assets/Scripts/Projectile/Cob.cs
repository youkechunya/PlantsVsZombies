using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Cob : MonoBehaviour
{
    [SerializeField] protected GameObject child;

    [SerializeField] protected GameObject explosionTrigger;
    [SerializeField] protected AudioClip explosionSound;
    protected float explosionRange;
    [SerializeField] protected int explosionDamage;
    [SerializeField] protected GameObject popcorn;
    [SerializeField] protected GameObject blackMark;
    protected float moveSpeed = 10f;
    protected LayerMask enemyLayer;
    protected bool radiance;
    protected GameObject shooter;

    protected Coroutine actionIEnumerator;

    public void Initialized(Vector3 startPosition, Vector3 targetPosition, LayerMask enemyLayer, GameObject shooter, bool radiance,float explosionRange)
    {
        this.enemyLayer = enemyLayer;
        this.shooter = shooter;
        this.radiance = radiance;
        this.explosionRange = explosionRange;

        transform.position = startPosition;
        if (actionIEnumerator != null)
            StopCoroutine(actionIEnumerator);
        actionIEnumerator = StartCoroutine(Action(targetPosition));
    }

    IEnumerator Action(Vector3 targetPosition)
    {
        child.transform.rotation = Quaternion.Euler(0, 0, 90);
        while (child.transform.position.y < 8f)
        {
            child.transform.position += new Vector3(0, Time.deltaTime * moveSpeed);
            yield return null;
        }
        yield return new WaitForSeconds(1.25f);
        child.transform.rotation = Quaternion.Euler(0, 0, 270);
        transform.position = targetPosition;
        targetPosition.y += 0.8f;
        while (child.transform.position.y > targetPosition.y)
        {
            child.transform.position += new Vector3(0, -Time.deltaTime * moveSpeed);
            yield return null;
        }
        Hit();
    }

    protected void Hit()
    {
        if (radiance)
        {
            Util.SpawnSun(ObjectManager.Instance.sun, transform.position, 5);
        }
        if (popcorn != null)
        {
            GameObject popcorn = ParticlePool.Instance.GetFromPool(this.popcorn.name);
            GameObject blackMark = ObjectPool.Instance.GetFromPool(this.blackMark.name);
            popcorn.transform.position = transform.position;
            blackMark.transform.position = transform.position;
        }
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(explosionRange, shooter, enemyLayer, new HashSet<int> { 0, 1, 2, 3, 4, 5 }, damage: explosionDamage, radiance: radiance);
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
