using UnityEngine;

public class Cabbage : BaseProjectile
{
    float rotation = 0;

    protected override void OnEnable()
    {
        base.OnEnable();
        rotation = Random.Range(0.0f, 360.0f);
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    protected override void Update()
    {
        base.Update();
        rotation -= Time.deltaTime * 500;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

}
