using System;
using UnityEngine;

/// <summary>
/// 等级系统
/// </summary>
public class VeterancySystem : MonoBehaviour
{
    public Action OnVeterancyUp;

    [SerializeField] private int experiment;
    public int Experiment
    {
        get { return experiment; }
        set
        {
            experiment = value;
            UpdateVeterancy();
        }
    }

    [HideInInspector] public BaseCharacter character;

    [SerializeField] private Sprite veteranSprite;
    [SerializeField] private Sprite eliteSprite;

    [HideInInspector] public float veterancyUpBrightnessI = 1.5f;
    [HideInInspector] public float veterancyUpBrightnessII = 4f;

    private int rank = 1;
    /// <summary>
    /// 当前等级
    /// </summary>
    public int Rank
    {
        get => rank;
        set
        {
            rank = value;
            if (rank == 2)
            {
                character.brightness = veterancyUpBrightnessI;
                veterancySpriteRenderer.sprite = veteranSprite;
                OnVeterancyUp?.Invoke();
            }
            else if (rank == 3)
            {
                character.brightness = veterancyUpBrightnessII;
                veterancySpriteRenderer.sprite = eliteSprite;
                OnVeterancyUp?.Invoke();
            }
        }
    }

    private SpriteRenderer veterancySpriteRenderer;

    private void Awake()
    {
        character = GetComponent<BaseCharacter>();
        veterancySpriteRenderer = transform.Find("pips_1").GetComponent<SpriteRenderer>();
    }

    /// <summary>
    ///  初始化
    /// </summary>
    private void OnEnable()
    {
        Initialized();
    }

    public void Initialized()
    {
        experiment = 0;
        rank = 1;
        veterancySpriteRenderer.sprite = null;
    }

    /// <summary>
    /// 更新等级
    /// </summary>
    private void UpdateVeterancy()
    {
        if (Rank == 1 && Experiment > character.cost * 3)
            Rank = 2;
        if (Rank == 2 && Experiment > character.cost * 6)
            Rank = 3;
    }

    /// <summary>
    /// 直接升级
    /// </summary>
    /// <param name="count"></param>
    public void InstantUpgrade(int count)
    {
        if (Rank >= 3) return;

        for (int i = 0; i < count; i++)
        {
            if (Rank == 1)
            {
                Experiment = character.cost * 3 + 1;
            }
            else if (Rank == 2)
            {
                Experiment = character.cost * 6 + 1;
            }
        }
    }

    /// <summary>
    /// 初始等级
    /// </summary>
    /// <param name="rank"></param>
    public void OriginRank(int rank)
    {
        this.rank = rank;
        if (character == null)
            character = GetComponent<BaseCharacter>();
        experiment = character.cost * (rank - 1) * 3;
        for (int i = 1; i < rank; i++)
        {
            character.VeterancyUpEvent();
        }
        if (veterancySpriteRenderer == null)
            veterancySpriteRenderer = transform.Find("pips_1").GetComponent<SpriteRenderer>();
        if (rank == 2)
            veterancySpriteRenderer.sprite = veteranSprite;
        else if (rank == 3)
            veterancySpriteRenderer.sprite = eliteSprite;
        character.Health = (int)character.maxHealth.GetValue();
    }
}
