using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class AdvantageBoard : MonoBehaviour
{
    public static AdvantageBoard Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public List<GameObject> levelList = new();

    [SerializeField] private int currentPage = 0;
    public int CurrentPage
    {
        get { return currentPage; }
        set
        {
            if (value < 0 || value > Mathf.FloorToInt((adventureLevel - 1) / 18))
                return;

            currentPage = value;

            for (int i = 0; i < levelList.Count; i++)
            {
                if (levelList[i] != null)
                    levelList[i].SetActive(false);
            }

            for (int i = 0; i < 18; i++)
            {
                int index = i + currentPage * 18;
                if (index < levelList.Count && index < AdventureLevel)
                {
                    if (levelList[index] != null)
                        levelList[index].SetActive(true);
                }
            }
        }
    }

    private static int adventureLevel = 1;
    public static int AdventureLevel
    {
        get { return adventureLevel; }
        set
        {
            adventureLevel = value;
        }
    }

    private void OnEnable()
    {
        CurrentPage = 0;
    }

    public void LastPage()
    {
        CurrentPage--;
    }

    public void NextPage()
    {
        CurrentPage++;
    }
}
