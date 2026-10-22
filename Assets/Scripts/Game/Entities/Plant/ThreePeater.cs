using System.Collections.Generic;
using UnityEngine;

public class ThreePeater : StraightShotPlant
{
    /// <summary>
    /// 发射点
    /// </summary>
    [SerializeField] protected Transform[] shootPointList;

    protected LevelConfig levelConfig;
    /// <summary>
    /// 每一行的偏移
    /// </summary>
    protected float eachRowYOffset;

    protected int currentPeaIndex = 0;

    protected bool mouseFocus;

    protected int edgeRowIndex;

    protected HeavyAttackTracker heavyAttackTracker;

    protected override void Awake()
    {
        heavyAttackTracker = GetComponent<HeavyAttackTracker>();
        if (heavyAttackTracker == null)
            heavyAttackTracker = gameObject.AddComponent<HeavyAttackTracker>();
        base.Awake();
    }

    protected override void Initialized()
    {
        levelConfig = FindAnyObjectByType<LevelManager>().levelConfig;
        base.Initialized();
    }

    protected override void ChangeRowEvent()
    {
        eachRowYOffset = levelConfig.gridConfig.grids[belongMap].EachRowOffset;
        edgeRowIndex = levelConfig.gridConfig.grids[belongMap].bottomRightCorner.x;
    }

    protected override void Update()
    {
        base.Update();

        if (veterancySystem.Rank != 2)
            return;

        if (!cursorFocus)
            return;

        UpdateLight(3f);
        if (Input.GetMouseButtonDown(0))
        {
            ChangePea();
            GameObject shining = ParticlePool.Instance.GetFromPool("Shining");
            shining.transform.position = transform.position;
            AudioManager.Instance.sfxPool.PlaySFX("prize");
        }
    }

    protected override bool Detected(Vector2 dir)
    {
        var center = QueryTargets(transform.position, dir, row);
        if (center != null && center.Count != 0)
            return true;

        var up = QueryTargets(transform.position + new Vector3(0, eachRowYOffset, 0), dir, row - 1);
        if (up != null && up.Count != 0)
            return true;

        var down = QueryTargets(transform.position + new Vector3(0, -eachRowYOffset, 0), dir, row + 1);
        if (down != null && down.Count != 0)
            return true;

        return false;
    }

    protected List<BaseZombie> QueryTargets(Vector2 center, Vector2 dir, int row)
    {
        return detector.DetectInBox(new DetectParams(center, dir, detectedRange, row, enemyLayer, onlyAntiAir, DivingDetect));
    }

    protected override void SpawnProjectile()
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
                    // 如果当前为最上面一行
                    if (row == levelConfig.gridConfig.grids[belongMap].topLeftCorner.x)
                    {
                        projectileRow = row;
                        pea.transform.position = new Vector3(pea.transform.position.x - 0.15f, pea.transform.position.y);
                        needChangeRow = false;
                    }
                    else
                    {
                        projectileRow = Row - 1;
                        projectileChangeRowY = transform.position.y + eachRowYOffset;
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
                        projectileRow = row;
                        pea.transform.position = new Vector3(pea.transform.position.x - 0.15f, pea.transform.position.y);
                        needChangeRow = false;
                    }
                    else
                    {
                        projectileRow = row + 1;
                        projectileChangeRowY = transform.position.y - eachRowYOffset;
                        needChangeRow = true;
                    }
                    break;
            }
            projectile.InitializedProjectile(projectileRow, gameObject,
                needChangeRow: needChangeRow, changeRowY: projectileChangeRowY, changeRowPosition: projectileChangeRowY);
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
