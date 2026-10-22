using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class FogManager : MonoBehaviour
{
    public static FogManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private readonly float fogScale = 0.87f;
    private bool[,] fogGrid;
    private GameObject[,] fogObjGrid;

    private readonly Dictionary<SpriteRenderer, int> fogLightCount = new();
     
    private bool blowed;
    public bool Blowed
    {
        get { return blowed; }
        set
        {
            if (value)
            {
                currentTimer = returnDuration;
            }
            blowed = value;

        }
    }

    private readonly float returnDuration = 20f;
    private float currentTimer = 0f;

    private void Update()
    {
        if (!blowed)
            return;

        if (currentTimer > 0)
        {
            currentTimer -= Time.deltaTime;
            return;
        }
        blowed = false;
        transform.DOMoveX(0.37f, 15f).OnComplete(() => transform.position = new(0.37f, 0.4f)).SetLink(gameObject);
    }

    protected void OnDestroy()
    {
        transform.DOKill();
    }

    public void GenerateFog(Sprite[] fogSprites, int mapX, int mapY, Vector2Int xRange, Vector2Int yRange)
    {
        transform.position = new Vector3(6f, 0.4f);
        fogGrid = new bool[mapX + 4, mapY + 4];
        fogObjGrid = new GameObject[mapX + 4, mapY + 4];
        for (int i = xRange.x; i <= xRange.y; i++)
        {
            for (int j = yRange.x; j <= yRange.y; j++)
            {
                int randomFog = Random.Range(0, fogSprites.Length);
                GameObject fog = new();
                SpriteRenderer fogSprite = fog.AddComponent<SpriteRenderer>();
                fogSprite.sprite = fogSprites[randomFog];
                fogSprite.sortingLayerName = "Character";
                fogSprite.sortingOrder = 9999;
                CircleCollider2D fogCollider = fog.AddComponent<CircleCollider2D>();
                fogCollider.radius = 0.1f;
                fogCollider.isTrigger = true;
                fog.transform.SetParent(transform);
                fog.transform.localPosition = new(-4.4f + 0.8f * i, -4.8f + 0.87f * j);
                fog.transform.localScale = Vector3.one * fogScale;
                fog.layer = LayerMask.NameToLayer("Fog");
                fogGrid[i, j] = true;
                fogObjGrid[i, j] = fog;
            }
        }
        transform.DOMoveX(0.37f, 2f).OnComplete(() => transform.position = new(0.37f, 0.4f)).SetLink(gameObject);
    }

    public void AddLight(SpriteRenderer fog)
    {
        if (fogLightCount.ContainsKey(fog))
        {
            fogLightCount[fog]++;
        }
        else
        {
            fogLightCount[fog] = 1;
            fog.DOColor(new Color(1, 1, 1, 0), 0.75f).SetLink(gameObject);
        }
    }

    public void RemoveLight(SpriteRenderer fog)
    {
        if (!fogLightCount.ContainsKey(fog)) return;

        fogLightCount[fog]--;
        if (fogLightCount[fog] <= 0)
        {
            fogLightCount.Remove(fog);
            fog.DOColor(Color.white, 0.75f).SetLink(gameObject);
        }
    }
}
