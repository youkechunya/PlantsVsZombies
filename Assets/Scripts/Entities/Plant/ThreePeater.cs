using DG.Tweening;
using UnityEngine;

public class ThreePeater : PeaShooter
{
    /// <summary>
    /// 发射点
    /// </summary>
    [SerializeField] protected Transform[] shootPointList;

    protected LevelConfig levelConfig;
    protected float detectedYOffset;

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
                detectedYOffset = 1f;
                edgeRowIndex = 4;
                break;
            case MapType.BackyardDay:
            case MapType.BackyardNight:
                detectedYOffset = 0.8f;
                edgeRowIndex = 5;
                break;
            case MapType.RoofDay:
            case MapType.RoofNight:
                detectedYOffset = 1f;
                edgeRowIndex = 4;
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

    protected override bool DetectedCondition()
    {
        return DetectedRay(transform.position, false, transform.right, true) ||
            DetectedRay(transform.position + new Vector3(0, detectedYOffset, 0), false, transform.right, true) ||
            DetectedRay(transform.position + new Vector3(0, -detectedYOffset, 0), false, transform.right, true);
    }

    public override void Attack()
    {
        for (int j = 0; j < 3; j++)
        {
            float x = shootPoint.position.x;
            // 发射豌豆
            GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
            // 设置初始坐标和旋转角
            pea.transform.SetPositionAndRotation(new Vector2(x, shootPoint.position.y), Quaternion.identity);
            // 获取子弹脚本
            BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
            // 子弹所属行
            int projectileRow = 0;
            // 子弹需要被移动到的 y 坐标
            float projectileChangeRowY = 0;
            // 是否需要改变行
            bool needChangeRow = false;
            switch (j)
            {
                // 上一行
                case 0:
                    // 如果当前为第 0 行（最上面一行）
                    if (row == 0)
                    {
                        projectileRow = 0;
                        pea.transform.position = new Vector3(pea.transform.position.x - 0.15f, pea.transform.position.y);
                        needChangeRow = false;
                    }
                    else
                    {
                        projectileRow = row - 1;
                        if (LevelManager.Instance.levelConfig.mapType == MapType.BackyardDay || LevelManager.Instance.levelConfig.mapType == MapType.BackyardNight)
                        {
                            if (projectileRow == 0 || projectileRow == 1 || projectileRow == 2)
                                projectileChangeRowY = 2 - projectileRow;
                            else
                                projectileChangeRowY = 2.4f - projectileRow;
                        }
                        else
                            projectileChangeRowY = 1.8f - projectileRow;
                        needChangeRow = true;
                    }
                    break;
                // 自身所属行
                case 1:
                    projectileRow = row;
                    projectileChangeRowY = transform.position.y;
                    needChangeRow = false;
                    break;
                // 下一行
                case 2:
                    // 如果在最后一行（最下面一行）
                    if (row == edgeRowIndex)
                    {
                        projectileRow = edgeRowIndex;
                        pea.transform.position = new Vector3(pea.transform.position.x - 0.15f, pea.transform.position.y);
                        needChangeRow = false;
                    }
                    else
                    {
                        projectileRow = row + 1;
                        if (LevelManager.Instance.levelConfig.mapType == MapType.BackyardDay || LevelManager.Instance.levelConfig.mapType == MapType.BackyardNight)
                        {
                            if (projectileRow == 0 || projectileRow == 1 || projectileRow == 2)
                                projectileChangeRowY = 2 - projectileRow;
                            else
                                projectileChangeRowY = 2.4f - projectileRow;
                        }
                        else
                            projectileChangeRowY = 1.8f - projectileRow;
                        needChangeRow = true;
                    }
                    break;
            }
            projectile.InitializedProjectile(projectileRow, gameObject, radiance: Radiance,
                needChangeRow: needChangeRow, changeRowY: projectileChangeRowY,changeRowPosition:projectileChangeRowY);
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        currentShootCount++;
        // 刷新冷却时间
        if (currentShootCount == ShootCount)
        {
            shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            currentShootCount = 0;
            shootCompleted = true;
            int attackLayer = animator.GetLayerIndex("Attack");
            animator.SetLayerWeight(attackLayer, 0);
            ChangeState(PlantState.Idle);
        }
    }

    protected void ChangePea()
    {
        if (veterancySystem.Rank == 2)
        {
            if (currentPeaIndex == 1)
                currentPeaIndex = 2;
            else
                currentPeaIndex = 1;

            currentProjectile = projectile[currentPeaIndex];
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[3];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            currentPeaIndex = 1;
            currentProjectile = projectile[currentPeaIndex];
        }
    }
}
