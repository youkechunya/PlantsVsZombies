using System.Collections;
using UnityEngine;

public class Ice : MonoBehaviour
{
    public LineRenderer line;

    public float returnDuration;
    public float currentTime;
    public int row;

    public GameObject bobsled;
    private readonly float spawnDuration = 12f;

    public ZombieSpawner spawner;

    private Coroutine spawnCoroutine;

    private void OnEnable()
    {
        spawnCoroutine = StartCoroutine(SpawnBobsled());
    }

    private void Update()
    {
        currentTime += Time.deltaTime;

        if (currentTime > returnDuration)
        {
            for (int i = 0; i < 9; i++)
            {
                GridManager.Instance.UpdateIceGrid(new Vector3Int(i - 6, LevelManager.Instance.totalRow - row - 4), 0);
            }
            Destroy(gameObject);
        }
    }

    private void OnDisable()
    {
        StopCoroutine(spawnCoroutine);
    }

    IEnumerator SpawnBobsled()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnDuration);
            GameObject bobsled = ObjectPool.Instance.GetFromPool(this.bobsled.name);
            bobsled.transform.position = line.GetPosition(1) + new Vector3(0, -0.86f, 0);
            Bobsled bobsledConfig = bobsled.GetComponent<Bobsled>();
            bobsledConfig.row = row;
            bobsledConfig.Spawner = spawner;
            bobsledConfig.ice = line;
            // Í¼²ãË³ÐòÒÀ´ÎÎªµ××ùÖ²Îï£¬°üÎ§Ö²Îïºó²ã£¬Ö²Îï£¬°üÎ§Ö²ÎïÇ°²ã£¬½©Ê¬ºó²ã£¨´ó²¿·Ö½©Ê¬£©£¬Ñ©ÇÁ³µºó²ã£¬½©Ê¬ÖÐ²ã£¬Ñ©ÇÁ³µÇ°²ã£¬½©Ê¬Ç°²ã
            bobsledConfig.spriteList[0].sortingOrder = row * 9 + 5;
            bobsledConfig.spriteList[1].sortingOrder = row * 9 + 7;
        }
    }

    public void ResetTime() => currentTime = 0;
}
