using System.Collections;
using UnityEngine;

public class RainHalfway : LevelMechanism
{
    [SerializeField] protected Color rainColor;
    [SerializeField] protected float turningTimer = 3f;

    protected Coroutine turningCoroutine;

    protected override void MechanismEvent()
    {
        GlobalManager.Instance.Rain();
        SunManager.Instance.NaturalSun = false;
        if (turningCoroutine != null)
            StopCoroutine(turningCoroutine);
        turningCoroutine = StartCoroutine(TurningColor());
    }

    private IEnumerator TurningColor()
    {
        float timer = turningTimer;
        while(timer > 0)
        {
            float t = 1 - timer / turningTimer;
            Color color = Color.Lerp(LevelManager.Instance.ambientLighting.color, rainColor, t);
            LevelManager.Instance.ambientLighting.color = color;
            timer -= Time.deltaTime;
            yield return null;
        }
        LevelManager.Instance.ambientLighting.color = rainColor;
    }
}
