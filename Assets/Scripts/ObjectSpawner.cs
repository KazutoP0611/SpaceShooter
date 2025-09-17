using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public enum ObjectType
    {
        PlayerHealth,
        EarthHealth
    }

    [Header("Game Object Settings")]
    [SerializeField] GameObject playerHealthPrefab;
    [SerializeField] GameObject earthHealthPrefab;

    [Header("Spawn 0Power Up Detials")]
    [SerializeField] GameObject powerUpPrefab;
    [SerializeField] Vector2 spawnPowerUpTimeRange;
    [SerializeField] Vector2 spawnPowerUpDelayTime;

    [Header("Star Details")]
    [SerializeField] GameObject starPrefab;
    [SerializeField] Vector2 spawnStarTimeRange;
    [SerializeField] Vector2 spawnStarDelayTime;

    [Header("Spawn Point Settings")]
    [SerializeField] float minSpawnPointPos;
    [SerializeField] float maxSpawnPointPos;
    [SerializeField] float spawnPointY;

    [Header("Spawn Settings")]
    [SerializeField] float playerHealthInSecs;
    [SerializeField] float earthHealthInSecs;
    [SerializeField] Transform playerHealthTransform;
    [SerializeField] Transform earthHealthTransform;

    List<GameObject> playerHealthList;
    List<GameObject> earthHealthList;
    int maxPlayerHealth;
    int maxEarthHealth;

    float playerSpawnTime = 0;
    float earthSpawnTime = 0;
    float spawnStarTime = 0;
    float spawnPowerUpTime = 0;

    bool canSpawnPlayerHealth = false;
    bool canSpawnEarthHealth = false;
    bool canSpawnStar = true;
    bool starSpawned = false;
    bool canSpawnPowerUp = true;
    bool powerUpSpawned = false;

    Coroutine afterSpawnStarCoroutine;
    Coroutine afterSpawnPowerUpCoroutine;

    private void Start()
    {
        playerHealthList = new List<GameObject>();
        earthHealthList = new List<GameObject>();

        spawnStarTime = Random.Range(spawnStarTimeRange.x, spawnStarTimeRange.y);
        spawnPowerUpTime = Random.Range(spawnPowerUpTimeRange.x, spawnPowerUpTimeRange.y);
    }

    private void Update()
    {
        if (canSpawnPlayerHealth)
        {
            SpawnPlayerHealthHandle();
        }
        CheckIfCanSpawnPlayerHealth();

        if (canSpawnEarthHealth)
        {
            SpawnEarthHealthHandle();
        }
        CheckIfCanSpawnEarthHealth();

        HandleSpawnStar();
        HandleSpawnPowerUp();
    }

    private void RandomSpawnStarTime()
    {
        spawnStarTime = Random.Range(spawnStarTimeRange.x, spawnStarTimeRange.y);
    }

    private void HandleSpawnStar()
    {
        if (canSpawnStar)
            spawnStarTime -= Time.deltaTime;

        if (spawnStarTime < 0 && !starSpawned)
        {
            //spawn star
            canSpawnStar = false;
            starSpawned = true;

            Instantiate
                (
                    starPrefab,
                    new Vector3(Random.Range(minSpawnPointPos, maxSpawnPointPos), spawnPointY, 0),
                    Quaternion.identity,
                    playerHealthTransform
                );
        }
    }

    public void StartAfterUnbeatbleWoreOff()
    {
        if (afterSpawnStarCoroutine != null)
            StopCoroutine(afterSpawnStarCoroutine);

        afterSpawnStarCoroutine = StartCoroutine(AfterSpawnedStar());
    }

    private IEnumerator AfterSpawnedStar()
    {
        yield return new WaitForSeconds(Random.Range(spawnStarDelayTime.x, spawnStarDelayTime.y));

        canSpawnStar = true;
        starSpawned = false;
        RandomSpawnStarTime();
    }

    private void HandleSpawnPowerUp()
    {
        if (canSpawnPowerUp)
            spawnPowerUpTime -= Time.deltaTime;

        if (spawnPowerUpTime < 0 && !powerUpSpawned)
        {
            canSpawnPowerUp = false;

            Instantiate
                (
                    powerUpPrefab,
                    new Vector3(Random.Range(minSpawnPointPos, maxSpawnPointPos), spawnPointY, 0),
                    Quaternion.identity,
                    playerHealthTransform
                );

            powerUpSpawned = true;

            if (afterSpawnPowerUpCoroutine != null)
                StopCoroutine(afterSpawnPowerUpCoroutine);

            afterSpawnPowerUpCoroutine = StartCoroutine(AfterSpawnedPowerUpCoroutine());
        }
    }

    private IEnumerator AfterSpawnedPowerUpCoroutine()
    {
        yield return new WaitForSeconds(Random.Range(spawnPowerUpDelayTime.x, spawnPowerUpDelayTime.y));

        spawnPowerUpTime = Random.Range(spawnPowerUpTimeRange.x, spawnPowerUpTimeRange.y);
        canSpawnPowerUp = true;
        powerUpSpawned = false;
    }

    public void SpawnPlayerHealth(int spawnHealth)
    {
        maxPlayerHealth = spawnHealth;
        canSpawnPlayerHealth = true;
    }

    public void SpawnEarthHealth(int spawnHealth)
    {
        maxEarthHealth = spawnHealth;
        canSpawnEarthHealth = true;
    }

    private void SpawnPlayerHealthHandle()
    {
        playerSpawnTime += Time.deltaTime;

        if (playerSpawnTime >= playerHealthInSecs)
        {
            GameObject playerHealth = Instantiate
                (
                    playerHealthPrefab,
                    new Vector3(Random.Range(minSpawnPointPos, maxSpawnPointPos), spawnPointY, 0),
                    Quaternion.identity,
                    playerHealthTransform
                );
            playerHealth.GetComponent<Falling>().Init(RemovePlayerHealthList);

            playerHealthList.Add(playerHealth);

            playerSpawnTime = 0;
        }
    }

    private void SpawnEarthHealthHandle()
    {
        earthSpawnTime += Time.deltaTime;

        if (earthSpawnTime >= earthHealthInSecs)
        {
            GameObject earthHealth = Instantiate
                (
                    earthHealthPrefab,
                    new Vector3(Random.Range(minSpawnPointPos, maxSpawnPointPos), spawnPointY, 0),
                    Quaternion.identity,
                    earthHealthTransform
                );
            earthHealth.GetComponent<Falling>().Init(RemoveEarthHealthList);

            earthHealthList.Add(earthHealth);

            earthSpawnTime = 0;
        }
    }

    private void CheckIfCanSpawnPlayerHealth()
    {
        if (maxPlayerHealth == 0)
        {
            canSpawnPlayerHealth = false;
            return;
        }

        if (playerHealthList.Count < maxPlayerHealth)
        {
            canSpawnPlayerHealth = true;
        }
        else
        {
            canSpawnPlayerHealth = false;
        }
    }

    private void CheckIfCanSpawnEarthHealth()
    {
        if (maxEarthHealth == 0)
        {
            canSpawnEarthHealth = false;
            return;
        }

        if (earthHealthList.Count < maxEarthHealth)
        {
            canSpawnEarthHealth = true;
        }
        else
        {
            canSpawnEarthHealth = false;
        }
    }

    void RemovePlayerHealthList(GameObject playerHealthObject)
    {
        playerHealthList.Remove(playerHealthObject);
    }

    void RemoveEarthHealthList(GameObject earthHealthObject)
    {
        earthHealthList.Remove(earthHealthObject);
    }

    public void DestroyAllObject()
    {
        canSpawnPlayerHealth = false;
        canSpawnEarthHealth = false;
        maxPlayerHealth = 0;
        maxEarthHealth = 0;

        foreach (Transform playerHealth in playerHealthTransform)
        {
            Destroy(playerHealth.gameObject);
        }

        foreach (Transform earthHealth in earthHealthTransform)
        {
            Destroy(earthHealth.gameObject);
        }
    }
}
