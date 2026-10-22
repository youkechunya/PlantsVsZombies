using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class TextController : MonoBehaviour
{
    public static TextController Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 文本预制体
    public GameObject textPrefab;
    // 当前游戏的信息文本提示
    public GameObject levelInfomationList;
    // 当前播放的句子索引
    public int textIndex = 0;
    public bool firstSoundPlay = false;

    private readonly Queue<GameObject> textPool = new();

    public void ShowText(string text, Color color)
    {
        StartCoroutine(ShowTextIEnumerator(text, color));
    }

    IEnumerator ShowTextIEnumerator(string text, Color color)
    {
        // 获取文本预制体
        GameObject textObj = GetFromPool();
        // 获取文本组件
        Infomation info = textObj.GetComponent<Infomation>();
        // 设置内容
        info.text.text = text;
        info.text.alignment = TextAlignmentOptions.Left;
        info.text.color = color;
        // 获取背景
        Image background = textObj.transform.GetChild(0).gameObject.GetComponent<Image>();
        // 强制更新布局使 preferredWidth 有效
        info.text.ForceMeshUpdate(true, true);
        yield return null;
        // 获取背景长度
        float textLength = info.text.preferredWidth;
        // 设置背景锚点
        background.rectTransform.anchorMin = new Vector2(0, 0.5f);
        background.rectTransform.anchorMax = new Vector2(0, 0.5f);
        background.rectTransform.pivot = new Vector2(0f, 0.5f);
        // 设置背景长度
        background.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textLength);
        background.rectTransform.anchoredPosition = new Vector2(0, 0);

        TMP_Text txt = textObj.GetComponentInChildren<TMP_Text>();
        txt.text = "";
        foreach (char t in text)
        {
            txt.text += t;
            if (textIndex == 0 && !firstSoundPlay)
            {
                AudioManager.Instance.sfxPool.PlaySFX(SfxType.message);
                firstSoundPlay = true;
            }
            else if (textIndex > 0)
            {
                AudioManager.Instance.sfxPool.PlaySFX(SfxType.text);
            }
            yield return new WaitForSeconds(0.04f);
        }
        textIndex += 1;
        yield return new WaitForSeconds(3f);
        ReturnToPool(textObj);
    }

    private GameObject GetFromPool()
    {
        if (textPool.Count == 0)
        {
            GameObject obj = Instantiate(textPrefab, levelInfomationList.transform);
            return obj;
        }
        else
        {
            GameObject obj = textPool.Dequeue();
            obj.SetActive(true);
            return obj;
        }
    }

    private void ReturnToPool(GameObject obj)
    {
        textPool.Enqueue(obj);
        obj.SetActive(false);
    }

    public void RefreshText()
    {
        textIndex = 0;
        firstSoundPlay = false;
    }
}
