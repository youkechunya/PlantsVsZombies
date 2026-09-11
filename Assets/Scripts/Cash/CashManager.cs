using TMPro;
using UnityEngine;

public class CashManager : MonoBehaviour
{
    public static CashManager Instance;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        floatCash = cash;
    }

    public int cash;
    private int finalCash;

    private readonly float baseSpeed = 10f;
    private readonly float speedFactor = 10f;
    private readonly float maxSpeed = 10000f;

    private float floatCash;

    [SerializeField] private TMP_Text cashText;

    private void Update()
    {
        if (cash < finalCash)
        {
            float speed = CalculateSpeed();

            floatCash += speed * Time.deltaTime;

            int newCash = Mathf.FloorToInt(floatCash);

            if (newCash >= finalCash)
            {
                newCash = finalCash;
                floatCash = finalCash;
            }

            if (newCash != cash)
            {
                cash = newCash;
            }
        }
        else if (cash > finalCash)
        {
            float speed = CalculateSpeed() * 0.8f;

            floatCash -= speed * Time.deltaTime;

            int newCash = Mathf.FloorToInt(floatCash);

            if (newCash <= finalCash)
            {
                newCash = finalCash;
                floatCash = finalCash;
            }

            if (newCash != cash)
            {
                cash = newCash;
            }
        }

        cashText.text = cash.ToString();
    }

    /// <summary>
    /// 计算当前速度
    /// </summary>
    private float CalculateSpeed()
    {
        float speed = baseSpeed + cash * speedFactor;
        speed = Mathf.Clamp(speed, baseSpeed, maxSpeed);
        return speed;
    }

    /// <summary>
    /// 增加资金
    /// </summary>
    public void AddCash(int amount)
    {
        if (amount <= 0) return;
        finalCash += amount;
    }

    /// <summary>
    /// 减少资金
    /// </summary>
    public void SubtractCash(int amount)
    {
        if (amount <= 0) return;
        finalCash = Mathf.Max(0, finalCash - amount);
    }
}