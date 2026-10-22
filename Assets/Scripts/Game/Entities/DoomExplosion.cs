using DG.Tweening;
using System.Collections;
using UnityEngine;

public class DoomExplosion : MonoBehaviour
{
    [SerializeField] private GameObject doomStem;

    private void OnEnable()
    {
        doomStem.transform.localScale = new Vector3(1.25f, 1, 1);
        StartCoroutine(Animation());
    }

    IEnumerator Animation()
    {
        doomStem.transform.DOScaleY(1.25f, 1f).SetLink(gameObject);
        doomStem.transform.DOLocalMoveY(0.5f, 1f).SetLink(gameObject);
        yield return new WaitForSeconds(1.25f);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
