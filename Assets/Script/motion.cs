using System.Collections;
using UnityEngine;

public class motion : MonoBehaviour
{
    public float speed = 10f;
    public float jumpForce = 3f;
    public float mouseSpeed = 0.1f; // تأثير حركة الماوس
    public float drag = 5f; // مقدار التباطؤ عند ترك الأزرار

    private Rigidbody rd;
    private bool isGrounded;

    public AudioSource footstepAudio;  // صوت الخطوات
    public AudioSource jumpAudioSource; // صوت القفز

    private void Awake()
    {
        rd = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked; // حبس الماوس داخل الشاشة

        // تأكد أن صوت الخطوات مربوط
        if (footstepAudio == null)
            footstepAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        // القفز
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rd.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;

            // تشغيل صوت القفز
            if (jumpAudioSource != null)
                jumpAudioSource.Play();
        }

        HandleFootsteps();
    }

    public void FixedUpdate()
    {
        float xinput = Input.GetAxis("Horizontal");
        float yinput = Input.GetAxis("Vertical");

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        Vector3 moveDirection = new Vector3(xinput + mouseX * mouseSpeed, 0f, yinput + mouseY * mouseSpeed);

        // نطبق الحركة
        rd.AddForce(moveDirection * speed, ForceMode.Force);

        // لو مفيش حركة من اللاعب (يعني ساب الكيبورد)
        if (moveDirection.magnitude < 0.1f)
        {
            // تقليل السرعة تدريجياً عن طريق تقليل الـ Velocity
            rd.velocity = Vector3.Lerp(rd.velocity, Vector3.zero, Time.fixedDeltaTime * drag);
        }
    }

    private void HandleFootsteps()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool isMoving = (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f) && isGrounded;

        if (footstepAudio != null)
        {
            if (isMoving)
            {
                if (!footstepAudio.isPlaying)
                    footstepAudio.Play();
            }
            else
            {
                footstepAudio.Pause();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
