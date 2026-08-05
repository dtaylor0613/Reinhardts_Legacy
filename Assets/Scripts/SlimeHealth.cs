using UnityEngine;

public class SlimeHealth : MonoBehaviour
{
    [Header("Health")]
    public float baseHealth = 2f;
    public float health = 2f;


    [Header("Rewards")]
    public int xpReward = 5;


    [HideInInspector]
    public WaveManager waveManager;


    void Start()
    {
        health = baseHealth;
    }


    public void SetWaveDifficulty(int wave)
    {
        // Increase health by 0.5 every wave
        health = baseHealth + ((wave - 1) * 0.5f);

        Debug.Log(
            "Slime health set to " + health +
            " on wave " + wave
        );
    }


    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Slime health: " + health);


        if (health <= 0)
        {
            Die();
        }
    }


    void Die()
    {
        Debug.Log("Slime died");


        PlayerLevel player = FindFirstObjectByType<PlayerLevel>();

        if (player != null)
        {
            player.GainXP(xpReward);
        }


        if (waveManager != null)
        {
            waveManager.EnemyDefeated();
        }
        else
        {
            Debug.LogWarning("Slime has no WaveManager!");
        }


        Destroy(gameObject);
    }
}