using UnityEngine;
using System.Collections;
using TMPro;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Settings")]
    public int currentWave = 0;
    public int totalWaves = 5;

    public int startingEnemies = 10;
    public float enemyMultiplier = 1.5f;


    [Header("Enemy Spawning")]
    public GameObject enemyPrefab;


    [Header("Terrain")]
    public Terrain terrain;
    public float spawnHeightOffset = 1f;
    public float minimumSpawnDistance = 30f;


    [Header("UI")]
    public TextMeshProUGUI waveText;


    private int enemiesAlive;


    void Start()
    {
        StartCoroutine(StartNextWave());
    }


    IEnumerator StartNextWave()
    {
        currentWave++;

        UpdateWaveText();


        int enemiesToSpawn = Mathf.RoundToInt(
            startingEnemies * Mathf.Pow(enemyMultiplier, currentWave - 1)
        );


        enemiesAlive = enemiesToSpawn;


        Debug.Log(
            "Wave " + currentWave +
            " started. Enemies: " +
            enemiesToSpawn
        );


        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnEnemy();

            yield return new WaitForSeconds(0.3f);
        }
    }


    void SpawnEnemy()
    {
        Vector3 spawnPosition;


        do
        {
            spawnPosition = GetRandomTerrainPosition();

        } while (
            Vector3.Distance(
                spawnPosition,
                GameObject.FindGameObjectWithTag("Player").transform.position
            ) < minimumSpawnDistance
        );


        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );


        // Assign wave damage scaling
        SlimeDamage slimeDamage = enemy.GetComponent<SlimeDamage>();

        if (slimeDamage != null)
        {
            slimeDamage.SetWaveDifficulty(currentWave);

            Debug.Log(
                "Slime damage set for Wave " + currentWave
            );
        }
        else
        {
            Debug.LogWarning(
                "Enemy prefab does not have SlimeDamage!"
            );
        }


        // Assign wave health scaling and WaveManager
        SlimeHealth slime = enemy.GetComponent<SlimeHealth>();

        if (slime != null)
        {
            slime.waveManager = this;

            slime.SetWaveDifficulty(currentWave);

            Debug.Log(
                "WaveManager and health assigned to slime"
            );
        }
        else
        {
            Debug.LogWarning(
                "Enemy prefab does not have SlimeHealth!"
            );
        }
    }


    Vector3 GetRandomTerrainPosition()
    {
        Vector3 terrainPosition = terrain.transform.position;


        float randomX = Random.Range(
            0f,
            terrain.terrainData.size.x
        );


        float randomZ = Random.Range(
            0f,
            terrain.terrainData.size.z
        );


        Vector3 samplePosition = new Vector3(
            terrainPosition.x + randomX,
            0,
            terrainPosition.z + randomZ
        );


        float height = terrain.SampleHeight(samplePosition);


        return new Vector3(
            samplePosition.x,
            terrainPosition.y + height + spawnHeightOffset,
            samplePosition.z
        );
    }


    public void EnemyDefeated()
    {
        enemiesAlive--;


        Debug.Log(
            "Enemies remaining: " +
            enemiesAlive
        );


        if (enemiesAlive <= 0)
        {
            if (currentWave < totalWaves)
            {
                Debug.Log("Starting next wave...");

                StartCoroutine(StartNextWave());
            }
            else
            {
                Debug.Log("All waves completed!");

                if (waveText != null)
                {
                    waveText.text = "Victory!";
                }
            }
        }
    }


    void UpdateWaveText()
    {
        if (waveText != null)
        {
            waveText.text = "Wave " + currentWave;
        }
        else
        {
            Debug.LogWarning(
                "Wave Text is not assigned!"
            );
        }
    }
}