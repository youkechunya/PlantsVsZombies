using System.Collections.Generic;
using UnityEngine;

public class TrainingManager : MonoBehaviour, ITechnologyManage
{
    private readonly List<Technology> unitList = new();

    public Technology CurrentProcess { get; set; }
    private int consume;
    private int currentConsume;

    private bool trainingStop;

    public float speed = 0.2f;

    public bool Running { get; set; }

    private bool pause;

    private readonly TrainingQueue trainingQueue = new();

    private void OnEnable()
    {
        GameEvents.OnGamePause += Pause;
        GameEvents.OnGameUnPause += UnPause;
    }

    private void Update()
    {
        if (pause)
            return;

        if (trainingStop)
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
            trainingStop = true;
        }
    }

    private void OnDisable()
    {
        GameEvents.OnGamePause -= Pause;
        GameEvents.OnGameUnPause -= UnPause;
    }

    public void OnTechnologyClick(Technology technology)
    {
        if (trainingStop)
        {
            trainingStop = false;
            return;
        }
        else
            trainingQueue.Enqueue((UnitTechnology)technology);
        if (CurrentProcess != null)
            return;
        Running = true;
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.Training);
        CurrentProcess = trainingQueue.Dequeue();
        CurrentProcess.UpdateSlider(1f);
        consume = technology.cost;
    }

    public void LockAll()
    {
        foreach (var item in unitList)
        {
            item.Lock();
        }
    }

    public void UnlockAll()
    {
        foreach (var item in unitList)
        {
            item.UnLock();
        }
    }

    public void OnFinishOnceUnit()
    {
        Running = false;
        TrainingOther();
    }

    public void OnHold(Technology technology)
    {
        trainingStop = true;
    }

    public void OnCancel(Technology technology)
    {
        DequeueUnit(technology);
    }

    public void TrainingOther()
    {
        trainingStop = false;
        currentConsume = 0;
        if (trainingQueue.Count() > 0)
        {
            CurrentProcess = trainingQueue.Dequeue();
            Running = true;
        }
        else
            CurrentProcess = null;
    }

    private void DequeueUnit(Technology technology)
    {
        if (!trainingQueue.Contains((UnitTechnology)technology))
            return;

        trainingQueue.Remove((UnitTechnology)technology);
    }

    public void RemoveAllTrainingUnit(UnitTechnology unitTechnology)
    {
        if (!trainingQueue.Contains(unitTechnology))
            return;

        trainingQueue.RemoveAll(unitTechnology);
    }

    public void AddUnitToList(Technology technology)
    {
        unitList.Add(technology);
    }

    private void Pause() => pause = true;
    private void UnPause() => pause = false;
}
