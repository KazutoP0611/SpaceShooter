using System.Linq;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    //[SerializeField] GameObject[] healths;
    //[SerializeField] GameObject[] earthHealths;

    [Header("Controllers")]
    [SerializeField] TimeCount timeCount;
    [SerializeField] EnemySpawner enemySpawner;
    [SerializeField] ObjectSpawner objectSpawner;
    [SerializeField] PanelController panelController;
    [SerializeField] HealthController playerHealthController;
    [SerializeField] HealthController earthHealthController;

    [Header("Health Settings")]
    [SerializeField] int maxPlayerHealth = 3;
    [SerializeField] int maxEarthHealth = 5;

    [Header("General")]
    [SerializeField] TextMeshProUGUI scoreConclusionText;
    [SerializeField] AudioSource bgmAudio;
    [SerializeField] AudioClip bgm;
    [SerializeField] AudioClip starSound;
    [SerializeField] float stopBGMIn = 3.0f;

    private int score = 0;
    private PlayerController player;

    int playerHealth;
    int earthHealth;

    private void Awake()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    private void Start()
    {
        timeCount.Init(ClearGame);

        playerHealthController.Init(maxPlayerHealth);
        earthHealthController.Init(maxEarthHealth);

        timeCount.SetCanCount(true);
        enemySpawner.SetSpawnEnemy(true);

        playerHealth = maxPlayerHealth;
        earthHealth = maxEarthHealth;
    }

    public void AddScore(int addedScore)
    {
        score += addedScore;
        scoreText.text = score.ToString();
    }

    public void UpdatePlayerHealth(int currentPlayerHealth)
    {
        playerHealth += currentPlayerHealth;
        //healths[playerHealth].SetActive(false);
        if (currentPlayerHealth > 0)
        {
            playerHealthController.AddHealth(playerHealth);
        }
        else
        {
            playerHealthController.LoseHealth(playerHealth);
        }

        objectSpawner.SpawnPlayerHealth(maxPlayerHealth - playerHealth);

        if (playerHealth == 0)
        {
            LoseGame();
        }
    }

    public void UpdateEarthHealth(int currentEarthHealth)
    {
        earthHealth += currentEarthHealth;
        //earthHealths[earthHealth].SetActive(false);
        if (currentEarthHealth > 0)
        {
            earthHealthController.AddHealth(earthHealth);
        }
        else
        {
            earthHealthController.LoseHealth(earthHealth);
        }

        objectSpawner.SpawnEarthHealth(maxEarthHealth - earthHealth);

        if (earthHealth == 0)
        {
            LoseGame();
        }
    }

    private void LoseGame()
    {
        player.Died();

        EndGameProgress(false);
    }

    private void ClearGame()
    {
        EndGameProgress(true);
    }

    private void EndGameProgress(bool clear)
    {
        objectSpawner.DestroyAllObject();

        timeCount.SetCanCount(false);
        enemySpawner.SetSpawnEnemy(false);
        enemySpawner.DestroyAllEnemy();
        scoreConclusionText.text = $"Score: {score}";

        panelController.TriggerGameOverPanel(clear);

        Invoke("StopBGM", stopBGMIn);
    }

    public void SetStarSound(bool active)
    {
        bgmAudio.Stop();

        bgmAudio.clip = active ? starSound : bgm;

        bgmAudio.Play(0);
    }

    private void StopBGM()
    {
        bgmAudio.Stop();
    }

    public void UnbeatableFinished()
    {
        SetStarSound(false);
        objectSpawner.StartAfterUnbeatbleWoreOff();
    }
}
