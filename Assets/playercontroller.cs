using UnityEngine;
using UnityEngine.UI; 

public class PlayerController : MonoBehaviour
{
    // Variabel Global
    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;
    private float currentSpeed;
    private float defaultCameraY = 0;
    private float timer;

    // Shared State
    private float moveInputX;
    private float moveInputZ;
    private bool isRunning;
    private bool isExhausted = false;

    [Header("Pengaturan Kamera")]
    public Transform playerCamera;
    public float mouseSensitivity = 100f;

    [Header("Pengaturan Gerak")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;

    [Header("Pengaturan Stamina")] 
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate = 15f; // Stamina habis dalam ~6-7 detik
    public float staminaRegenRate = 10f; // Stamina isi ulang dalam 10 detik
    public Slider staminaBar; // Slot untuk UI Slider

    [Header("Pengaturan Head Bob")]
    public float walkBobSpeed = 14f;
    public float walkBobAmount = 0.05f;
    public float runBobSpeed = 18f;
    public float runBobAmount = 0.1f;
    
    [Header("Pengaturan Senter")]
    public Light flashlight;

    [Header("Pengaturan Peta")]
    public GameObject mapPanel;

    [Header("Pengaturan Audio")]
    public AudioClip walkSound;
    public AudioClip runSound;
    public AudioClip senterNyalaSound;
    public AudioClip senterMatiSound;
    public AudioClip mapBukaSound;
    public AudioClip mapTutupSound;
    
    public AudioSource footstepSource; 
    public AudioSource sfxSource;      

    [Header("Pengaturan Fisika")]
    public float gravity = -9.81f;

    void Start()
    {
        Time.timeScale = 1f; // Paksa waktu berjalan normal
        AudioListener.pause = false; // Pastikan suara tidak mute
        Cursor.lockState = CursorLockMode.Locked; // Kunci kursor mouse
        Cursor.visible = false; // Sembunyikan kursor
        
        controller = GetComponent<CharacterController>();
        
        // Inisialisasi Stamina Penuh
        currentStamina = maxStamina;
        if (staminaBar != null)
        {
            staminaBar.maxValue = maxStamina;
            staminaBar.value = currentStamina;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        if (flashlight != null) flashlight.enabled = false;
        if (mapPanel != null) mapPanel.SetActive(false);
        
        defaultCameraY = playerCamera.localPosition.y;
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement(); 
        HandleGravity();
        HandleFlashlight();
        HandleMap();
        HandleHeadBob(); 
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovement()
    {
        moveInputX = Input.GetAxisRaw("Horizontal");
        moveInputZ = Input.GetAxisRaw("Vertical");
        
        Vector3 move = transform.right * moveInputX + transform.forward * moveInputZ;
        bool isMoving = move.magnitude > 0.1f;

        // --- LOGIKA STAMINA (ANTI-FLICKER) ---
        bool isTryingToRun = Input.GetKey(KeyCode.LeftShift);
        
        // Syarat Lari: Shift + Gerak + Tidak Sedang Kecapekan
        if (isTryingToRun && isMoving && !isExhausted)
        {
            isRunning = true;
            currentSpeed = runSpeed;
            
            // Kurangi stamina
            currentStamina -= staminaDrainRate * Time.deltaTime;

            // Jika stamina habis total, aktifkan mode "Kecapekan"
            if (currentStamina <= 0)
            {
                currentStamina = 0;
                isExhausted = true; // Pemain dilarang lari dulu
            }
        }
        else
        {
            isRunning = false;
            currentSpeed = walkSpeed;

            // Isi ulang stamina
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
            }

            // Jika stamina sudah terisi minimal 20%, cabut status "Kecapekan"
            // Angka 20f ini adalah buffer agar tidak flicker
            if (currentStamina >= 20f) 
            {
                isExhausted = false;
            }
        }

        // Clamp (Jaga-jaga)
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        // Update UI Slider
        if (staminaBar != null)
        {
            staminaBar.value = currentStamina;
            
            // Opsional: Ubah warna bar jadi merah saat kecapekan (Visual Feedback)
            Image fillImage = staminaBar.fillRect.GetComponent<Image>();
            if (fillImage != null)
            {
                fillImage.color = isExhausted ? Color.red : Color.white; 
            }
        }
        // ---------------------------
        
        // Logika Audio
        bool isMovingOnGround = controller.isGrounded && isMoving;
        if (isMovingOnGround)
        {
            AudioClip clipToPlay = isRunning ? runSound : walkSound;

            // Cek agar tidak restart audio jika klipnya sama
            if (footstepSource.clip != clipToPlay || !footstepSource.isPlaying) 
            {
                footstepSource.clip = clipToPlay; 
                footstepSource.Play();            
            }
        }
        else
        {
            footstepSource.Stop(); 
        }

        controller.Move(move.normalized * currentSpeed * Time.deltaTime);
    }

    private void HandleGravity()
    {
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f; 
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleFlashlight()
    {
        if (Input.GetKeyDown(KeyCode.F) && flashlight != null)
        {
            if (!flashlight.enabled) sfxSource.PlayOneShot(senterNyalaSound); 
            else sfxSource.PlayOneShot(senterMatiSound); 
            flashlight.enabled = !flashlight.enabled;
        }
    }

    private void HandleMap()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && mapPanel != null)
        {
            if (!mapPanel.activeSelf) sfxSource.PlayOneShot(mapBukaSound); 
            else sfxSource.PlayOneShot(mapTutupSound); 
            mapPanel.SetActive(!mapPanel.activeSelf);
        }
    }

    private void HandleHeadBob()
    {
        bool isMoving = controller.isGrounded && (Mathf.Abs(moveInputX) > 0.1f || Mathf.Abs(moveInputZ) > 0.1f);

        if (isMoving)
        {
            float bobSpeed = isRunning ? runBobSpeed : walkBobSpeed;
            float bobAmount = isRunning ? runBobAmount : walkBobAmount;

            timer += Time.deltaTime * bobSpeed;
            float newY = defaultCameraY + Mathf.Sin(timer) * bobAmount;

            playerCamera.localPosition = new Vector3(playerCamera.localPosition.x, newY, playerCamera.localPosition.z);
        }
        else
        {
            timer = 0;
            playerCamera.localPosition = new Vector3(
                playerCamera.localPosition.x,
                Mathf.Lerp(playerCamera.localPosition.y, defaultCameraY, Time.deltaTime * 8f), 
                playerCamera.localPosition.z
            );
        }
    }
}