using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 10;
    public int currentHealth;


    [Header("UI")]
    public Slider healthBar;


    void Start()
    {
        currentHealth = maxHealth;

        UpdateHealthBar();
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthBar();


        if (currentHealth <= 0)
        {
            Die();
        }
    }


    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealthBar();
    }


    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;

        // Adds the same amount of HP without full healing
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealthBar();
    }


    void UpdateHealthBar()
    {
        Debug.Log(
            "Updating HP Bar: " + currentHealth + "/" + maxHealth
        );

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }


    void Die()
    {
        Debug.Log("Player died!");

        SceneManager.LoadScene("Untitled");
    }
}