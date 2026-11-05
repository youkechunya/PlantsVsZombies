using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        GetComponentInParent<Canvas>().worldCamera = Camera.main;
    }

    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.F))
        //{
        //    board.SetActive(!board.activeInHierarchy);
        //}
    }

    private readonly Dictionary<Type, TMP_Text> scoreTextDict = new();
    private readonly Dictionary<Type, int> scoreDict = new();
    // 展示框
    [SerializeField] private GameObject content;
    // 展示条预制体
    [SerializeField] private GameObject listObj;

    [SerializeField] private GameObject board;

    public void AddNewType(Type type)
    {
        if (type == null)
            return;
        if (!scoreDict.ContainsKey(type))
        {
            scoreDict.Add(type, 0);
            GameObject list = Instantiate(listObj, content.transform);
            list.transform.localScale = Vector3.one;
            GameObject showObj = Instantiate(GetObject(type), list.transform);
            showObj.transform.localPosition = new Vector3(-480, -2);
            showObj.transform.rotation = Quaternion.identity;
            showObj.transform.localScale *= 1.5f;
            scoreTextDict.Add(type, list.GetComponentInChildren<TMP_Text>());
        }
    }

    public void AddScore(Type type, int score)
    {
        if (type == null)
            return;
        if (scoreDict.ContainsKey(type))
        {
            scoreDict[type] += score;
            scoreTextDict[type].text = $"输出：{scoreDict[type]}";
        }
    }

    private GameObject GetObject(Type type)
    {
        GameObject result = Resources.Load<GameObject>($"Prefabs/AlmanacPlant/{type}");
        if (result == null)
            result = Resources.Load<GameObject>($"Prefabs/AlmanacZombie/{type}");
        return result;
    }
}
