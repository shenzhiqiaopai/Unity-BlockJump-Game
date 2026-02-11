using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject blockPrefab;   // 障碍物预制体
    public GameObject bonusPrefab;  //生成奖励方块
    public float spawnIntervalMin = 1f;
    public float spawnIntervalMax = 3f;
    public float minHeight = 0.5f;
    public float maxHeight = 2f;
    public float moveSpeed = 5f; //移动速度

    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = Random.Range(spawnIntervalMin, spawnIntervalMax);
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SpawnBlock();
            timer = Random.Range(spawnIntervalMin, spawnIntervalMax);
        }
    }

    void SpawnBlock()
    {
        float height = Random.Range(minHeight, maxHeight);
        Vector3 spawnPos = new Vector3(20f, height, 0);

        // 30% 概率生成奖励方块
        GameObject prefabToSpawn =
            Random.value < 0.3f ? bonusPrefab : blockPrefab;


        GameObject block = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        MoveLeft mover = block.AddComponent<MoveLeft>();
        mover.speed = moveSpeed;
    }
}
