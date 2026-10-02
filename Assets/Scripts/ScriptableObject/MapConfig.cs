using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/MapConfig")]
public class MapConfig : ScriptableObject
{
    [Serializable]
    public class Map
    {
        [Header("µÿøÈ≈‰÷√")]
        public Sprite mapSprite;
        public Vector3 mapPosition = new(1.6f, 0, 0);
        public float mapScale = 1;

        [Header("ÀÆ≥ÿ≈‰÷√")]
        public bool hasPool;
        public Vector3 poolPosition = new(0.726f, -0.6125f, 0);
        public Vector3 poolScale = new(7.2f, 1.5f);

        [Header("Œ›∂•≈‰÷√")]
        public bool onRoof;

        [Header("œ‡ª˙◊¯±Í")]
        public Vector2 cameraPosition;

        [Header("±ﬂΩÁ…Ë÷√")]
        public float top;
        public float bottom;
        public float left;
        public float right;
    }

    [Header("µÿÕº≈‰÷√")]
    public List<Map> maps;
    public bool spawnSun;
}
