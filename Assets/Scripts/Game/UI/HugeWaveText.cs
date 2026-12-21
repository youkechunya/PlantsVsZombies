using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HugeWaveText : MonoBehaviour
{
    Image image;

    [SerializeField] private Sprite hugewave;
    [SerializeField] private Sprite finalwave;

    public ZombieSpawner spawner;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        StartCoroutine(ShowText());
    }

    IEnumerator ShowText()
    {
        image.sprite = hugewave;
        image.SetNativeSize();
        image.transform.localScale = new Vector3(4, 4, 4);
        AudioManager.Instance.sfxPool.PlaySFX("hugewave");
        image.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 3f).SetLink(gameObject);
        yield return new WaitForSeconds(6.4f);
        if (spawner.LevelConfig.type != LevelType.Endless && spawner.Wave == spawner.LevelConfig.totalWave)
        {
            image.sprite = finalwave;
            image.SetNativeSize();
            image.transform.localScale = new Vector3(4, 4, 4);
            AudioManager.Instance.sfxPool.PlaySFX("finalwave");
            image.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 1.5f).SetLink(gameObject);
            yield return new WaitForSeconds(2.5f);
        }
        int flagIndex = spawner.CurrentFlagWave;
        int index = (spawner.LevelConfig.flagWave - 1) - ((flagIndex - 2) % spawner.LevelConfig.flagWave);
        spawner.flagBar.flags[index].GetComponent<Animator>().SetTrigger("trigger");
        gameObject.SetActive(false);
    }
}
