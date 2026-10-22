using System.Collections;
using UnityEngine;

public class Splotlight : MonoBehaviour
{
    private Coroutine lightCoroutine;
    [SerializeField] private SpriteRenderer splotlight1;
    [SerializeField] private SpriteRenderer splotlight2;

    private Color yellowColor = new(1, 1, 0.75f, 0.25f);
    private Color pinkColor = new(1, 0.75f, 1, 0.25f);
    private Color redColor = new(1, 0.6f, 0.6f, 0.25f);
    private Color cyanColor = new(0.81f, 1, 1, 0.25f);
    private Color blueColor = new(0.7f, 0.7f, 1, 0.25f);

    public GameObject follower;

    private void OnEnable()
    {
        if (lightCoroutine != null)
            StopCoroutine(lightCoroutine);
        lightCoroutine = StartCoroutine(LightChange());
    }

    private void Update()
    {
        transform.position = follower.transform.position;
    }

    private void OnDisable()
    {
        StopCoroutine(lightCoroutine);
    }

    private IEnumerator LightChange()
    {
        LightColorChange(yellowColor);
        yield return new WaitForSeconds(2f);
        while (true)
        {
            LightColorChange(yellowColor);
            yield return new WaitForSeconds(1f);
            LightColorChange(pinkColor);
            yield return new WaitForSeconds(1f);
            LightColorChange(redColor);
            yield return new WaitForSeconds(1f);
            LightColorChange(cyanColor);
            yield return new WaitForSeconds(1f);
            LightColorChange(blueColor);
            yield return new WaitForSeconds(1f);
        }
    }

    private void LightColorChange(Color color)
    {
        splotlight1.color = color;
        splotlight2.color = color;
    }
}
