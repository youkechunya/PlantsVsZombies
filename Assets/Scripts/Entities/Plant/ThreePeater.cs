using DG.Tweening;
using System.Drawing;
using UnityEngine;

public class ThreePeater : PeaShooter
{
    /// <summary>
    /// 发射点
    /// </summary>
    [SerializeField] protected Transform[] shootPointList;

    protected LevelConfig levelConfig;
    protected float yOffset;

    protected int currentPeaIndex = 0;

    protected bool mouseFocus;

    protected int edgeRowIndex;

    protected override void OnEnable()
    {
        base.OnEnable();
        levelConfig = FindAnyObjectByType<LevelManager>().levelConfig;

        switch (levelConfig.mapType)
        {
            case MapType.FrontyardDay:
            case MapType.FrontyardNight:
                yOffset = 1f;
                edgeRowIndex = 4;
                break;
            case MapType.BackyardDay:
            case MapType.BackyardNight:
                yOffset = 0.8f;
                edgeRowIndex = 5;
                break;
            case MapType.Roof:
                break;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (veterancySystem.Rank != 2)
            return;

        if (collision.CompareTag("Cursor"))
        {
            if (!mouseFocus)
            {
                mouseFocus = true;
                UpdateLight(3f);
            }
            if (Input.GetMouseButtonDown(0))
            {
                ChangePea();
                GameObject shining = ParticlePool.Instance.GetFromPool("Shining");
                shining.transform.position = transform.position;
                AudioManager.Instance.sfxPool.PlaySFX("prize");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (veterancySystem.Rank != 2)
            return;

        if (collision.CompareTag("Cursor"))
        {
            mouseFocus = false;
            UpdateLight(1f);
        }
    }

    protected override void UpdateIdle()
    {
        if (!DetectedRay(transform.position, false, transform.right) &&
            !DetectedRay(transform.position + new Vector3(0, yOffset, 0), false, transform.right) &&
            !DetectedRay(transform.position + new Vector3(0, -yOffset, 0), false, transform.right))
            return;

        shootCompleted = false;
        ChangeState(PlantState.Action);
    }

    public override void Attack()
    {
        for (int i = 0; i < shootCount; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                float x = shootPoint.position.x;
                // 发射豌豆
                GameObject pea = ObjectPool.Instance.GetFromPool(this.pea.name);
                pea.transform.SetPositionAndRotation(new Vector2(x, shootPoint.position.y), Quaternion.identity);
                BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
                switch (j)
                {
                    case 0:
                        if (row == 0)
                        {
                            projectile.Row = 0;
                            pea.transform.position = new Vector3(pea.transform.position.x - 0.15f, pea.transform.position.y);
                        }
                        else
                        {
                            projectile.Row = row - 1;
                            if (LevelManager.Instance.levelConfig.mapType == MapType.BackyardDay || LevelManager.Instance.levelConfig.mapType == MapType.BackyardNight)
                            {
                                if (projectile.Row == 0 || projectile.Row == 1 || projectile.Row == 2)
                                    projectile.changeRowY = 2 - projectile.Row;
                                else
                                    projectile.changeRowY = 2.4f - projectile.Row;
                            }
                            else
                                projectile.changeRowY = 1.8f - projectile.Row;
                            projectile.startMovingTween = projectile.transform.parent.DOMoveY(projectile.changeRowY, 0.3f);
                        }
                        projectile.needChangeRow = true;
                        break;
                    case 1:
                        projectile.Row = row;
                        projectile.needChangeRow = false;
                        break;
                    case 2:
                        if (row == edgeRowIndex)
                        {
                            projectile.Row = edgeRowIndex;
                            pea.transform.position = new Vector3(pea.transform.position.x - 0.15f, pea.transform.position.y);
                        }
                        else
                        {
                            projectile.Row = row + 1;
                            if (LevelManager.Instance.levelConfig.mapType == MapType.BackyardDay || LevelManager.Instance.levelConfig.mapType == MapType.BackyardNight)
                            {
                                if (projectile.Row == 0 || projectile.Row == 1 || projectile.Row == 2)
                                    projectile.changeRowY = 2 - projectile.Row;
                                else
                                    projectile.changeRowY = 2.4f - projectile.Row;
                            }
                            else
                                projectile.changeRowY = 1.8f - projectile.Row;
                            projectile.startMovingTween = projectile.transform.parent.DOMoveY(projectile.changeRowY, 0.3f);
                        }
                        projectile.needChangeRow = true;
                        break;
                }

                projectile.Shooter = gameObject;
            }
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        // 刷新冷却时间
        shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        ShootCompleted();
    }

    protected void ChangePea()
    {
        if (veterancySystem.Rank == 2)
        {
            if (currentPeaIndex == 1)
                currentPeaIndex = 2;
            else
                currentPeaIndex = 1;

            pea = projectile[currentPeaIndex];
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            pea = projectile[3];
            return;
        }
        if (upgradeCount == 0)
        {
            pea = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            currentPeaIndex = 1;
            pea = projectile[currentPeaIndex];
        }
    }
}
