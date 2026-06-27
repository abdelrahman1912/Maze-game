using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public AudioClip buttonClickSound;   // صوت الزر
    private AudioSource audioSource;

    void Start()
    {
        // تأكد إن فيه AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void StartGame()
    {
        PlayClickSound();
        Invoke("LoadGameScene", 0.3f); // نأخر المشهد عشان نسمع الصوت
    }

    void LoadGameScene()
    {
        SceneManager.LoadScene("SampleScene"); // غير الاسم حسب مشهدك
    }

    public void QuitGame()
    {
        PlayClickSound();
        Invoke("QuitApp", 0.3f); // نأخر الخروج برضو
    }

    void QuitApp()
    {
        Debug.Log("Quit button pressed");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void PlayClickSound()
    {
        if (buttonClickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(buttonClickSound);
        }
    }
}
