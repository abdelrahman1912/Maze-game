using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;  // مهم عشان نقدر نغير المشاهد

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public TMP_Text playerHealth;
    public GameObject gameOverUI;

    public AudioClip deathSound;
    private AudioSource audioSource;

    public string mainMenuSceneName = "main menu"; // اسم مشهد المينيو بالضبط

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthUI();

        if (currentHealth == 0)
        {
            Die();
        }
    }

    // دالة زيادة الصحة عند جمع Health Pickup
    public void IncreaseHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        playerHealth.text = "Health: " + currentHealth.ToString();
    }

    void Die()
    {
        Debug.Log("Player Died");

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        // نوقف اللعبة فورًا
        Time.timeScale = 0f;

        if (deathSound != null && audioSource != null)
            audioSource.PlayOneShot(deathSound);

        StartCoroutine(ShowMenuAfterDelay());
    }

    IEnumerator ShowMenuAfterDelay()
    {
        float delay = (deathSound != null) ? deathSound.length : 3f;
        yield return new WaitForSecondsRealtime(delay);

        // تحميل مشهد المينيو
        Time.timeScale = 1f; // قبل تحميل المشهد لازم تفعل الزمن تاني
        SceneManager.LoadScene(mainMenuSceneName);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
