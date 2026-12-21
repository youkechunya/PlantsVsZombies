using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class EndlessSaveSystem
{
    /// <summary>
    /// 第一个是关卡 ID，第二个是存档的 ID
    /// </summary>
    /// <param name="levelID"></param>
    /// <param name="archiveID"></param>
    /// <returns></returns>
    private static string GetSavePath(int levelID, int archiveID)
    => Path.Combine(Application.persistentDataPath, $"survivalSave{levelID}_{archiveID}.json");

    public static bool HasSave(int levelID, int archiveID)
        => File.Exists(GetSavePath(levelID, archiveID));

    public static void Save(int levelID, int archiveID, EndlessData data)
        => File.WriteAllText(GetSavePath(levelID, archiveID), JsonUtility.ToJson(data, true));

    public static EndlessData Load(int levelID, int archiveID)
    {
        string path = GetSavePath(levelID, archiveID);
        if (!File.Exists(path))
            return null;

        try
        {
            EndlessData data = JsonUtility.FromJson<EndlessData>(File.ReadAllText(path));
            if (data != null && data.plantDatas == null)
                data.plantDatas = new List<EndlessData.PlantData>();
            if (data != null && data.zombieDatas == null)
                data.zombieDatas = new List<EndlessData.ZombieData>();
            if (data != null && data.selectedCard == null)
                data.selectedCard = new List<int>();
            return data;
        }
        catch
        {
            return null;
        }
    }

    public static void Delete(int levelID, int archiveID)
    {
        string path = GetSavePath(levelID, archiveID);
        if (File.Exists(path))
            File.Delete(path);
    }

    public static EndlessData Capture()
    {
        EndlessData data = new();

        // 植物
        BasePlant[] plants = Object.FindObjectsOfType<BasePlant>();
        foreach (BasePlant plant in plants)
        {
            if (plant == null || !plant.gameObject.activeInHierarchy || plant.IsDead)
                continue;

            VeterancySystem veterancy = plant.GetComponent<VeterancySystem>();
            data.plantDatas.Add(new EndlessData.PlantData
            {
                prefabName = plant.name.Replace("(Clone)", "").Trim(),
                cellPosition = plant.CellPosition,
                rank = veterancy != null ? veterancy.Rank : 1,
                experiment = veterancy != null ? veterancy.Experiment : 0,
                currentHealth = plant.Health,
                state = plant.SaveState(),
            });
        }

        // 僵尸
        foreach (var kv in ZombieSpawner.Instance.zombieList)
        {
            GameObject obj = kv.Value;
            if (obj == null || !obj.activeInHierarchy)
                continue;

            BaseZombie zombie = obj.GetComponent<BaseZombie>();
            if (zombie == null || zombie.IsDead)
                continue;

            VeterancySystem veterancy = obj.GetComponent<VeterancySystem>();
            data.zombieDatas.Add(new EndlessData.ZombieData
            {
                prefabName = zombie.zombieType.ToString(),
                row = zombie.Row,
                position = zombie.transform.position,
                rank = veterancy != null ? veterancy.Rank : 1,
                experiment = veterancy != null ? veterancy.Experiment : 0,
                currentHealth = zombie.Health,
                bewitched = zombie.buffManager.ExistBuff(BuffType.Bewitched),
                armorHps = zombie.armor != null ? zombie.armor.GetArmorHPs() : null,
            });
        }

        data.allowedZombieTypes.Clear();
        foreach (ZombieType t in ZombieSpawner.Instance.AllowedZombieTypes)
            data.allowedZombieTypes.Add((int)t);

        // 子弹
        foreach (BaseBullet bullet in Object.FindObjectsOfType<BaseBullet>())
        {
            if (bullet == null || !bullet.gameObject.activeInHierarchy)
                continue;

            EndlessData.BulletData bd = bullet.CaptureData();
            if (bd != null)
                data.bulletDatas.Add(bd);
        }

        // 选卡
        foreach (Seed seed in SeedManager.Instance.selectedSeedList)
        {
            if (seed == null || seed.seedData == null)
                continue;

            data.selectedCard.Add(seed.seedData.id);
            data.selectedCardCooldown.Add(seed.currentCooldown);
        }

        // 波次 / 轮次
        data.currentWave = ZombieSpawner.Instance.SpawnedWave;
        data.currentCompletedFlag = ZombieSpawner.Instance.CurrentFlagWave - 1;
        data.currentRound = ZombieSpawner.Instance.CurrentRound;
        data.nextWaveRemain = ZombieSpawner.Instance.Wave != ZombieSpawner.Instance.SpawnedWave ? 0f : ZombieSpawner.Instance.NextWaveRemain;
        data.remainForcedEnterSelectedDuration = Time.time - ZombieSpawner.Instance.ForcedRemainTime;

        // 道具 / 副官
        LevelPackage package = GlobalManager.Instance.currentLevelPackage;
        data.propType = package.propType;
        data.wheelBarrowCooldown = 0f;
        foreach (PropMovement prop in Object.FindObjectsOfType<PropMovement>())
        {
            if (prop.propType == PropType.WheelBarrow)
            {
                data.wheelBarrowCooldown = prop.CooldownRemain;
                break;
            }
        }
        data.adjutant = package.Adjutant;
        data.carriedSun = SunManager.Instance.Sun;
        data.difficult = DifficultManager.currentDifficult;

        return data;
    }

    public static void Restore(EndlessData data, LevelConfig levelConfig)
    {
        // 底盘植物（睡莲/花盆）先放，上面的植物后放，否则挂不上
        for (int pass = 0; pass < 2; pass++)
        {
            foreach (EndlessData.PlantData pd in data.plantDatas)
            {
                bool isGround = pd.prefabName == "LilyPad" || pd.prefabName == "Pot";
                if ((pass == 0) != isGround)
                    continue;

                GameObject obj = ObjectPool.Instance.GetFromPool(pd.prefabName);
                if (obj == null)
                    continue;

                Util.DirectPlacement(obj, levelConfig, pd.cellPosition, 1, false);

                if (obj.TryGetComponent<VeterancySystem>(out var veterancy))
                {
                    veterancy.OriginRank(pd.rank);
                    veterancy.Experiment = pd.experiment;
                }

                BasePlant plant = obj.GetComponent<BasePlant>();
                plant.Health = pd.currentHealth;
                plant.LoadState(pd.state);
            }
        }

        foreach (EndlessData.ZombieData zd in data.zombieDatas)
            ZombieSpawner.Instance.RestoreZombie(zd);

        // 子弹
        foreach (EndlessData.BulletData bd in data.bulletDatas)
        {
            GameObject shooterObj = FindShooterPlant(bd);
            if (shooterObj == null)
                continue;

            GameObject obj = ObjectPool.Instance.GetFromPool(bd.prefabName);
            if (obj == null)
                continue;

            BaseBullet bullet = obj.GetComponentInChildren<BaseBullet>(true);
            if (bullet == null)
            {
                GameEvents.OnReturnToPool(obj.name, obj);
                continue;
            }

            bullet.RestoreData(bd, shooterObj);
        }
        if (data.wheelBarrowCooldown > 0f)
        {
            foreach (PropMovement prop in Object.FindObjectsOfType<PropMovement>())
            {
                if (prop.propType == PropType.WheelBarrow && prop.gameObject.activeInHierarchy)
                {
                    prop.RestoreCooldown(data.wheelBarrowCooldown);
                    break;
                }
            }
        }
        SunManager.Instance.Sun = data.carriedSun;
    }

    private static GameObject FindShooterPlant(EndlessData.BulletData bd)
    {
        if (string.IsNullOrEmpty(bd.shooterPrefabName))
            return null;

        foreach (BasePlant plant in Object.FindObjectsOfType<BasePlant>())
        {
            if (plant == null || plant.IsDead)
                continue;
            if (plant.CellPosition != bd.shooterCell)
                continue;
            if (plant.name.Replace("(Clone)", "").Trim() != bd.shooterPrefabName)
                continue;

            return plant.gameObject;
        }

        return null;
    }

    public const int ArchiveCount = 5;
    public const string EmptyArchiveName = "空白存档";

    /// <summary>
    /// 存档标题：空槽→空白存档，没起名→存档+编号
    /// </summary>
    public static string GetArchiveTitle(int levelID, int archiveID)
    {
        EndlessData data = Load(levelID, archiveID);
        if (data == null)
            return EmptyArchiveName;

        return string.IsNullOrWhiteSpace(data.archiveName)
            ? $"存档{archiveID}"
            : data.archiveName;
    }

    /// <summary>
    /// CompletedFlag 文本：最高 / 当前（空槽返回空串）
    /// </summary>
    public static string GetFlagText(int levelID, int archiveID)
    {
        EndlessData data = Load(levelID, archiveID);
        if (data == null)
            return string.Empty;

        int current = data.currentCompletedFlag;
        int best = current;
        if (levelID > 0 && levelID - 1 < GlobalManager.Instance.survivalHighestFlags.Length)
            best = Mathf.Max(GlobalManager.Instance.survivalHighestFlags[levelID - 1], current);

        return $"最高：{best}旗帜\n当前：{current}旗";
    }
}
