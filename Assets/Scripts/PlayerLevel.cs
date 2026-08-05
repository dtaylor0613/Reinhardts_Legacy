using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerLevel : MonoBehaviour
{
    [Header("Experience")]
    public int level = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 5;
    public float xpMultiplier = 1.1f;


    [Header("UI")]
    public Slider xpSlider;
    public GameObject levelUpPanel;
    public TextMeshProUGUI levelText;


    [Header("Player Stats")]
    public StarterAssets.ThirdPersonController movement;
    public PlayerHealth playerHealth;
    public SwordHitbox swordHitbox;


    void Start()
    {
        xpSlider.maxValue = xpToNextLevel;
        xpSlider.value = currentXP;

        levelUpPanel.SetActive(false);

        UpdateLevelText();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    public void GainXP(int amount)
    {
        currentXP += amount;

        if (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }

        xpSlider.value = currentXP;
    }


    void LevelUp()
    {
        level++;

        currentXP -= xpToNextLevel;

        xpToNextLevel = Mathf.RoundToInt(
            xpToNextLevel * xpMultiplier
        );

        xpSlider.maxValue = xpToNextLevel;
        xpSlider.value = currentXP;

        UpdateLevelText();

        OpenLevelUpMenu();
    }


    void UpdateLevelText()
    {
        levelText.text = "Level " + level;
    }


    void OpenLevelUpMenu()
    {
        Time.timeScale = 0f;

        levelUpPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void IncreaseMovement()
    {
        movement.MoveSpeed += 0.25f;
        movement.SprintSpeed += 0.25f;

        CloseMenu();
    }


    public void IncreaseDamage()
    {
        swordHitbox.damage += 1;

        CloseMenu();
    }


    public void IncreaseHealth()
    {
        playerHealth.IncreaseMaxHealth(2);

        if (playerHealth.currentHealth > playerHealth.maxHealth)
        {
            playerHealth.currentHealth = playerHealth.maxHealth;
        }

        CloseMenu();
    }


    void CloseMenu()
    {
        levelUpPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
    }
}