using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;  // عشان نقدر نغير المشاهد

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    public GameObject winImage;
    public GameObject winText;

    public int totalCoins = 3;
    private int collectedCoins = 0;

    public TMP_Text coinCountText;

    public AudioClip coinSound;
    public AudioClip winSound;
    private AudioSource audioSource;

    public string mainMenuSceneName = "main menu";  // اسم مشهد المينيو بالضبط

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoin()
    {
        collectedCoins++;
        Debug.Log("Coins: " + collectedCoins);

        if (coinSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(coinSound);
        }

        UpdateCoinUI();

        if (collectedCoins >= totalCoins)
        {
            StartCoroutine(ShowWinImageAndReturnToMenu());
        }
    }

    void UpdateCoinUI()
    {
        if (coinCountText != null)
        {
            coinCountText.text = "Coins: " + collectedCoins.ToString() + " / " + totalCoins.ToString();
        }
    }

    IEnumerator ShowWinImageAndReturnToMenu()
    {
        Debug.Log("🎉 Level Finished!");

        if (winImage != null) winImage.SetActive(true);
        if (winText != null) winText.SetActive(true);

        // نوقف اللعبة فوراً عشان تمنع الحركة أو التفاعل
        Time.timeScale = 0f;

        if (winSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(winSound);
            yield return new WaitForSecondsRealtime(winSound.length);  // ننتظر الصوت ينتهي
        }
        else
        {
            yield return new WaitForSecondsRealtime(3f);  // أو 3 ثواني لو مفيش صوت
        }

        // قبل تحميل المشهد لازم نفعل الزمن تاني
        Time.timeScale = 1f;

        // تفعيل مؤشر الماوس والظهور عشان تقدر تختار في المينيو
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
