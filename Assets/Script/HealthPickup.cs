using System.Collections;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healthAmount = 20;
    public AudioClip pickupSound;

    private AudioSource audioSource;
    private Renderer rend;
    private Collider coll;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        rend = GetComponent<Renderer>();
        coll = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.IncreaseHealth(healthAmount);
            }

            // نخفي الشكل والتصادم فورًا
            if (rend != null) rend.enabled = false;
            if (coll != null) coll.enabled = false;

            // نشغل الصوت
            if (pickupSound != null)
            {
                audioSource.PlayOneShot(pickupSound);
            }

            // نحذف العنصر بعد انتهاء الصوت
            StartCoroutine(DestroyAfterSound());
        }
    }

    IEnumerator DestroyAfterSound()
    {
        float delay = (pickupSound != null) ? pickupSound.length : 0.5f;
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}
