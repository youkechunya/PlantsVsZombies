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

    public Vector3 originPos;
    private float strength = 0;
    public bool shake;

    private void Update()
    {
        if (!shake)
            return;

        float x = (Mathf.PerlinNoise(Time.time * 50, 0) - 0.5f) * strength;
        float y = (Mathf.PerlinNoise(0, Time.time * 50) - 0.5f) * strength;
        transform.localPosition = originPos + new Vector3(x, y, -10);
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
