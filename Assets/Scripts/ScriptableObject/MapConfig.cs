using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/MapConfig")]
public class MapConfig : ScriptableObject
{
    [Header("µÿÕº≈‰÷√")]
    public Sprite mapSprite;
    public Vector3 mapPosition;
    public float mapScale = 1;
    public bool spawnSun;

    [Header("ÀÆ≥ÿ≈‰÷√")]
    public bool hasPool;
    public Sprite poolSprite;

    [Header("Œ›∂•≈‰÷√")]
    public bool onRoof;
}
