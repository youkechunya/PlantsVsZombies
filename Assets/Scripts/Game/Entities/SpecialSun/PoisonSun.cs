using System.Collections;
using UnityEngine;

public class PoisonSun : SpecialSun
{
    protected void OnEnable()
    {
        EffectTime = 5f;
    }

    protected override IEnumerator Effect()
    {
        float timer = 0;

        // 初始获取所有僵尸
        affectedZombies.Clear();
        foreach (var zombie in FindObjectsOfType<BaseZombie>())
            affectedZombies.Add(zombie);

        foreach (var zombie in affectedZombies)
        {
            if (LayerMask.LayerToName(zombie.gameObject.layer) != "Zombie")
                continue;

            if (zombie != null)
            {
                if (Spawner.TryGetComponent(out BaseCharacter character))
                    if (zombie.BelongMap != character.BelongMap)
                        continue;
                zombie.buffManager.AddBuff(BuffType.Poison, Spawner.GetComponent<BaseCharacter>());
            }
        }

        // 持续效果期间
        while (timer < effectTime)
        {
            timer += Time.deltaTime;

            // 检查并添加新生成的僵尸
            foreach (var zombie in FindObjectsOfType<BaseZombie>())
            {
                if (Spawner.TryGetComponent(out BaseCharacter character))
                    if (zombie.BelongMap != character.BelongMap)
                        continue;
                if (!affectedZombies.Contains(zombie) && LayerMask.LayerToName(zombie.gameObject.layer) == "Zombie")
                {
                    affectedZombies.Add(zombie);
                    zombie.buffManager.AddBuff(BuffType.Poison, Spawner.GetComponent<BaseCharacter>());
                }
            }

            yield return null;
        }

        affectedZombies.Clear();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
