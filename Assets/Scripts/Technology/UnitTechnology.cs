using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnitTechnology : Technology
{
    [SerializeField] protected TMP_Text countText;
    protected int count;

    protected override void OnEnable()
    {
        base.OnEnable();
        count = 0;
        CountShowable(false);
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.menucl);
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (onHold)
            {
                if (textObject.activeInHierarchy)
                    textObject.SetActive(false);
                onHold = false;
            }
            else
            {
                count++;
                Training();
            }
            technologyManager.OnTechnologyClick(this);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (!technologyManager.Running)
                return;

            // 如果当前建造的为该单位
            if (technologyManager.CurrentProcess == this)
            {
                if (completed || onHold)
                {
                    if (count == 0)
                        return;

                    ReduceCount();

                    if (count == 0)
                    {
                        cooldown.fillAmount = 0;
                        textObject.SetActive(false);
                        onHold = false;
                        completed = false;
                        TrainingManager trainingManager = (TrainingManager)technologyManager;
                        trainingManager.TrainingOther();
                    }
                    technologyManager.OnCancel(this);
                    AudioManager.Instance.adjutant.PlaySound(AdjutantSound.Cancel);
                }
                else
                {
                    onHold = true;
                    technologyManager.OnHold(this);
                    ShowTextTip();
                    AudioManager.Instance.adjutant.PlaySound(AdjutantSound.OnHold);
                }
            }
            // 否则直接减少建造数量
            else
            {
                if (count == 0)
                    return;

                ReduceCount();
                technologyManager.OnCancel(this);
            }
        }
    }

    private void ReduceCount()
    {
        count--; 
        Training();
    }

    private void CountShowable(bool showable) => countText.transform.parent.gameObject.SetActive(showable);

    public override void Completed()
    {
        completed = true;
        ShowTextTip();
        Invoke(nameof(Finish), 0.1f);
    }

    public override void Finish()
    {
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitReady);
        technologyManager.OnFinishOnceUnit();
        completed = false;
        textObject.SetActive(false);
        ReduceCount();
    }

    public void Training()
    {
        if (((technologyManager.CurrentProcess == this || technologyManager.CurrentProcess == null) && count > 1)
            || ((technologyManager.CurrentProcess != null && technologyManager.CurrentProcess != this) && count > 0))
        {
            CountShowable(true);
        }
        else
        {
            CountShowable(false);
        }
        countText.text = count.ToString();
    }
}
