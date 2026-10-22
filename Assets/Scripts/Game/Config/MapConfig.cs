using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/MapConfig")]
public class MapConfig : ScriptableObject
{
    [Serializable]
    public class Map
    {
        [Header("地块配置")]
        public Sprite mapSprite;
        public Vector3 mapPosition = new(1.6f, 0, 0);
        public float mapScale = 1;

        [Header("水池配置")]
        public bool hasPool;
        public Vector3 poolPosition = new(0.726f, -0.6125f, 0);
        public Vector3 poolScale = new(7.2f, 1.5f);

        [Header("屋顶配置")]
        public bool onRoof;

        [Header("相机坐标")]
        public Vector2 cameraPosition;

        [Header("边界设置")]
        public float top;
        public float bottom;
        public float left;
        public float right;
    }

    [Header("地图配置")]
    public List<Map> maps;
    public bool spawnSun;
}
