using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private Vector3 originPos;
    private Vector3 targetPos;
    private float strength = 0;
    public bool shake;

    public bool staticScreen;

    private void Update()
    {
        if (!shake)
            return;

        float x = (Mathf.PerlinNoise(Time.time * 50, 0) - 0.5f) * strength;
        float y = (Mathf.PerlinNoise(0, Time.time * 50) - 0.5f) * strength;
        if (staticScreen)
            originPos = new Vector3(0, 0, -10);
        else
            originPos = transform.position;
        targetPos = originPos + new Vector3(x, y);
        targetPos.z = -10;
        transform.localPosition = targetPos;
    }

    public void Shake(float strength, float time)
    {
        CancelInvoke();
        StartCoroutine(ShakeIEnumerator(strength, time));
    }

    IEnumerator ShakeIEnumerator(float strength, float time)
    {
        shake = true;
        this.strength = strength;
        yield return new WaitForSeconds(time);
        shake = false;
        this.strength = 0;
    }
}
