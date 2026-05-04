using System.Collections;
using UnityEngine;

public class PoisonSun : SpecialSun
{
    protected override void OnEnable()
    {
        base.OnEnable();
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
                zombie.OnDebuffGetter += zombie.TryPoisoning;
                zombie.OnDebuffGetter?.Invoke(true);
            }
        }

        // 持续效果期间
        while (timer < effectTime)
        {
            timer += Time.deltaTime;

            // 检查并添加新生成的僵尸
            foreach (var zombie in FindObjectsOfType<BaseZombie>())
            {
                if (!affectedZombies.Contains(zombie) && LayerMask.LayerToName(zombie.gameObject.layer) == "Zombie")
                {
                    affectedZombies.Add(zombie);
                    zombie.OnDebuffGetter += zombie.TryPoisoning;
                    zombie.OnDebuffGetter?.Invoke(true);
                }
            }

            yield return null;
        }

        foreach (var zombie in affectedZombies)
        {
            if (zombie != null)
            {
                zombie.OnDebuffGetter -= zombie.TryPoisoning;
            }
        }

        affectedZombies.Clear();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
