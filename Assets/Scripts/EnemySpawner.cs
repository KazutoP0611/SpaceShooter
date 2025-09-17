using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Transform Settings")]
    [SerializeField] bool useFixedSpawnPoint = true;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] Transform spawnParent;

    [Header("Spawn Point Settings")]
    [SerializeField] float minSpawnPointPos;
    [SerializeField] float maxSpawnPointPos;
    [SerializeField] float spawnPointY;

    [Header("Spawn Time Settings")]
    [SerializeField] float minSpawnInSecs;
    [SerializeField] float maxSpawnInSecs;
    [SerializeField] float spawnRepeatRate;

    [Header("Prefabs Settings")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject obstablePrefab; //may be I will create multiple;

    [Header("Enemy Skin")]
    public Sprite[] meteorSkins;

    float time;
    float spawnInSecs;
    bool canSpawnEnemy = false;

    private void Start()
    {
        Init();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Init();
    }

    private void Init()
    {
        RandomSpawnTime();
        time = 0;
        //InvokeRepeating("SpawnEnemy", spawnInSecs, spawnRepeatRate);
    }

    public void SetSpawnEnemy(bool canSpawn)
    {
        canSpawnEnemy = canSpawn;
    }

    public void DestroyAllEnemy()
    {
        foreach (Transform enemy in spawnParent)
        {
            Destroy(enemy.gameObject);
        }
    }

    private void Update()
    {
        if (canSpawnEnemy)
        {
            time += Time.deltaTime;

            if (time >= spawnInSecs)
            {
                SpawnEnemy();

                time = 0;

                RandomSpawnTime();
            }
        }
    }

    private void RandomSpawnTime()
    {
        spawnInSecs = Random.Range(minSpawnInSecs, maxSpawnInSecs);
    }

    private void SpawnEnemy()
    {
        Vector3 spawnPos = new Vector3(0, spawnPointY, 0);
        if (useFixedSpawnPoint)
        {
            int spawnPointIndex = Random.Range(0, spawnPoints.Length);
            spawnPos = spawnPoints[spawnPointIndex].position;
        }
        else
        {
            spawnPos.x = Random.Range(minSpawnPointPos, maxSpawnPointPos);
        }

        //Spawn Enemy
        GameObject enemyObject = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        //float redValue = Random.Range(0.0f, 1.0f);
        //float greenValue = Random.Range(0.0f, 1.0f);
        //float blueValue = Random.Range(0.0f, 1.0f);

        SpriteRenderer rend = enemyObject.GetComponent<SpriteRenderer>();
        rend.sprite = meteorSkins[Random.Range(0, meteorSkins.Length)];
        //rend.color = new Color(redValue, greenValue, blueValue);

        enemyObject.transform.parent = spawnParent;

        //Spawn Enemy Bullet
        if (useFixedSpawnPoint)
        {
            int spawnPointIndex = Random.Range(0, spawnPoints.Length);
            spawnPos = spawnPoints[spawnPointIndex].position;
        }
        else
        {
            spawnPos.x = Random.Range(minSpawnPointPos, maxSpawnPointPos);
        }
        GameObject enemyBullet = Instantiate(obstablePrefab, spawnPos, Quaternion.identity);
        enemyBullet.transform.parent = spawnParent;
    }
}
