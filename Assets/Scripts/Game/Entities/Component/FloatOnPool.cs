using UnityEngine;

public class FloatOnPool : MonoBehaviour
{
    public float floatHeight = 0.03f;
    public float floatSpeed = 2f;

    private float randomFloat;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
        randomFloat = Random.value * 100;
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed + randomFloat) * floatHeight;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);
    }
}
