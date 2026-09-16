using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour, ITechnologyManage
{
    private readonly List<Technology> constructionList = new();

    public Technology CurrentProcess {  get; set; }
    private int consume;
    private int currentConsume;

    private bool buildingStop;

    public float speed = 0.2f;

    public bool Running { get; set; }

    private bool pause;

    private void OnEnable()
    {
        GameEvents.OnGamePause += Pause;
        GameEvents.OnGameUnPause += UnPause;
    }

    private void Update()
    {
        if (pause)
            return;

        if (buildingStop)
            return;

        if (CurrentProcess == null)
            return;

        int perConsume = (int)(100 * speed);
        if (CashManager.Instance.cash < perConsume)
            return;

        currentConsume += perConsume;
        CashManager.Instance.SubtractCash(perConsume);
        CurrentProcess.UpdateSlider(1 - (float)currentConsume / (float)consume);
        if (currentConsume == consume)
        {
            CurrentProcess.Completed();
            buildingStop = true;
        }
    }

    private void OnDisable()
    {
        GameEvents.OnGamePause -= Pause;
        GameEvents.OnGameUnPause -= UnPause;
    }

    public void OnTechnologyClick(Technology technology)
    {
        if (buildingStop)
        {
            buildingStop = false;
            return;
        }
        if (Running)
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.BuildingInProgress);
            return;
        }
        LockAll();
        Running = true;
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.Building);
        technology.UnLock();
        CurrentProcess = technology;
        CurrentProcess.UpdateSlider(1f);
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

    public void UnlockAll()
    {
        foreach (var item in constructionList)
        {
            item.UnLock();
        }
    }

    public void OnFinishOnceUnit()
    {
        Running = false;
        buildingStop = false;
        CurrentProcess = null;
        currentConsume = 0;
        UnlockAll();
    }

    public void OnHold(Technology technology)
    {
        buildingStop = true;
    }

    public void OnCancel(Technology technology)
    {
        buildingStop = false;
        CashManager.Instance.AddCash(currentConsume);
        OnFinishOnceUnit();
    }

    private void Pause() => pause = true;
    private void UnPause() => pause = false;
}
