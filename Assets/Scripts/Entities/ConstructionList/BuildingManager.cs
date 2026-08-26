using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour, ITechnologyManage
{
    private bool building;

    private List<Technology> constructionList = new();

    private Technology currentBuilding;
    private int consume;
    private int currentConsume;

    private bool buildingStop;

    private void Update()
    {
        if (buildingStop)
            return;

        if (currentBuilding == null)
            return;

        if (CashManager.Instance.cash <= 0)
            return;

        currentConsume++;
        currentBuilding.UpdateSlider(1 - (float)currentConsume / (float)consume);
        if (currentConsume == consume)
        {
            currentBuilding.Completed();
            buildingStop = true;
        }
    }

    public void OnTechnologyClick(Technology technology)
    {
        if (building)
        {
            //AudioManager.Instance.adjutant.PlaySound("");
            return;
        }
        building = true;
        LockAll();
        technology.UnLock();
        currentBuilding = technology;
        currentBuilding.UpdateSlider(1f);
        consume = technology.cost;
    }

    public void AddConstructionToList(Technology construction)
    {
        constructionList.Add(construction);
    }

    public void LockAll()
    {
        foreach (var item in constructionList)
        {
            item.Lock();
        }
    }
}
