using System.Collections;
using UnityEngine;

public class GasterBlaster : MonoBehaviour
{
    //发射点
    private Vector2 shootPoint;
    public Vector2 ShootPoint
    {
        get { return shootPoint; }
        set
        {
            shootPoint = value;

            //数据初始化
            Color color = transform.GetComponent<SpriteRenderer>().color;
            transform.GetComponent<SpriteRenderer>().color = new Color(color.r, color.g, color.b, 1);
            shootSpeed = 3f;
            isShoot = false;
            gbLightingSize = 0f;
            gbLight.localScale = new Vector3(0, gbLight.transform.localScale.y, 0);
            transform.position += transform.up * 5f;
            movingTime = 0;
            startWaiting = false;
            lighting.GetComponent<GasterBlasterLighting>().shooter = shooter;
        }
    }
    //光束
    [SerializeField] private Transform gbLight;
    private float gbLightingSize = 0.3f;
    /// <summary>
    /// 光束的最大宽度
    /// </summary>
    private float gbLightingMaxSize = 0.3f;
    private bool gbTurn = false;

    private Rigidbody2D rb;
    private Animator anim;

    //移动判定
    private bool isShoot = false;
    private bool canMove = false;

    //速度
    private readonly float moveSpeed = 10f;
    private float shootSpeed = 0.1f;

    //音效
    [SerializeField] private AudioSource shootSound;

    public bool isFinal;
    [SerializeField] private Transform mainPoint;

    [SerializeField] private GameObject lighting;

    public float _waitingTime = 0f;
    /// <summary>
    /// 等待发射光束时间
    /// </summary>
    public float WaitingTime
    {
        get { return _waitingTime; }
        set
        {
            _waitingTime = value;
            Invoke(nameof(Return), WaitingTime + 5);
        }
    }
    /// <summary>
    /// 判断是否进入等待
    /// </summary>
    private bool startWaiting = false;

    private float movingTime = 0;

    public GameObject shooter;

    public enum GasterBlasterSize
    {
        normal,
        big,
        thin,
        huge,
        custom
    }

    public GasterBlasterSize gasterBlasterSize;
    public GasterBlasterSize Size
    {
        get { return gasterBlasterSize; }
        set
        {
            gasterBlasterSize = value;
            if (gasterBlasterSize == GasterBlasterSize.thin)
            {
                transform.localScale = new Vector3(2f, 3.25f, 0);
            }
            else if (gasterBlasterSize == GasterBlasterSize.big)
            {
                transform.localScale = new Vector3(3.83f, 3.83f, 0);
            }
            else if (gasterBlasterSize == GasterBlasterSize.huge)
            {
                transform.localScale = new Vector3(5.4f, 5.4f, 0);
            }
            else if (gasterBlasterSize == GasterBlasterSize.normal)
            {
                transform.localScale = new Vector3(2.2286f, 2.2286f, 0);
            }

            if (gasterBlasterSize == GasterBlasterSize.thin)
                gbLightingMaxSize = 0.25f;
            else
                gbLightingMaxSize = 0.3f;
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        //检测是否到达发射点
        if (Vector3.Distance(transform.position, ShootPoint) <= 0.01 && !startWaiting)
        {
            startWaiting = true;
            StartCoroutine(ShootLighting());
        }

        if (isShoot)
        {
            anim.SetTrigger("shoot");
            if (canMove)
            {
                shootSpeed += 0.1f;
                rb.velocity = transform.up * shootSpeed;
                movingTime += Time.deltaTime;
                if (movingTime > 2.5)
                {
                    rb.velocity = Vector2.zero;
                }
            }
            if (gbTurn)
            {
                gbLight.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
                //光波出现
                if (gbLightingSize < gbLightingMaxSize)
                    gbLightingSize += 0.03f;
                else
                    gbLightingSize = gbLightingMaxSize;
                gbLight.localScale = new Vector3(gbLightingSize, gbLight.transform.localScale.y);
                if (gbLightingSize >= gbLightingMaxSize && !isFinal)
                {
                    gbTurn = false;
                }
            }
            else
            {
                //光波消失
                if (gbLightingSize > 0f)
                {
                    SpriteRenderer lightingSprite = lighting.GetComponent<SpriteRenderer>();
                    TurningTheTransparent(lightingSprite, 0);
                    gbLightingSize -= 0.03f;
                    gbLight.localScale = new Vector3(gbLightingSize, gbLight.transform.localScale.y);

                }
                else
                    gbLight.localScale = new Vector3(0, 12.5f, 0);
            }
        }
        else
        {
            //平滑移动到发射点
            transform.position = Vector3.Lerp(transform.position, ShootPoint, Time.deltaTime * moveSpeed);
        }
    }

    IEnumerator ShootLighting()
    {
        yield return new WaitForSeconds(WaitingTime);
        isShoot = true;
    }

    void LightingTurnner()
    {
        gbTurn = true;
    }

    #region 透明度变小
    void TurningTheTransparent(SpriteRenderer sprite, int a)
    {
        if (!gbTurn)
        {
            Color newColor = sprite.color;
            if (newColor.a > a)
            {
                newColor.a -= 0.1f;
            }
            else
            {
                newColor.a = a;
            }
            sprite.color = newColor;
        }
    }
    #endregion

    public void ShootMove()
    {
        canMove = true;
    }

    public void ShootSound()
    {
        shootSound.Play();
    }

    void Return()
    {
        Destroy(gameObject);
    }
}
