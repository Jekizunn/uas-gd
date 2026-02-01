using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class KuntilanakAI : MonoBehaviour
{
    [Header("Komponen Utama")]
    private NavMeshAgent agent;
    private Transform player;
    private PlayerController playerController;
    private Transform playerCamera;
    private Animator animator;

    private enum State { Patrol, Chase, Stunned }
    private State currentState;

    [Header("Pengaturan Jarak")]
    public float chaseRange = 15f;
    public float audioCueRange = 25f;
    public float attackDistance = 2f;

    [Header("Pengaturan Stun")]
    public float stunDuration = 5f;
    public float stunTimeRequired = 2f;
    public float stunCheckInterval = 0.1f;
    [Range(0.5f, 1.0f)]
    public float stunAimThreshold = 0.9f;
    private bool isStunned = false;
    private float stunProgressTimer = 0f;
    private Coroutine stunCheckCoroutine;

    [Header("Pengaturan Patroli")]
    public Transform[] patrolPoints;
    private int currentPatrolIndex = -1; // Mulai dari -1 biar start point jadi 0
    private bool movingForward = true;

    [Header("Pengaturan Respawn")]
    public Transform respawnPoint; // Masukkan Empty Object "RespawnPoint_Masjid"

    [Header("Pengaturan Audio")]
    public AudioClip warningSound;
    public AudioSource warningAudioSource;
    public AudioClip chaseMusic;
    public AudioSource chaseMusicSource;
    public AudioClip stunSound;
    public float fadeSpeed = 0.5f;

    [Header("Pengaturan Jumpscare")]
    public GameObject jumpscareUI; 
    public AudioClip jumpscareSound;
    public CanvasGroup blackScreen; // Masukkan Panel Hitam

    [Header("Visual")]
    private Renderer kuntiRenderer; // Otomatis cari di child
    private Color originalColor;

    private bool isPlayerInChaseRange = false;

    [Header("Bad Ending")]
    public GameObject badEndingPanel; // Slot untuk Panel yang baru kita buat
    public CanvasGroup badEndingCanvasGroup;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        kuntiRenderer = GetComponentInChildren<Renderer>();
        if (kuntiRenderer != null) originalColor = kuntiRenderer.material.color;

        // Setup Audio
        if (warningAudioSource != null) { warningAudioSource.clip = warningSound; warningAudioSource.loop = true; warningAudioSource.volume = 0; }
        if (chaseMusicSource != null) { chaseMusicSource.clip = chaseMusic; chaseMusicSource.loop = true; chaseMusicSource.volume = 0; }

        // Trigger
        SphereCollider triggerCollider = GetComponent<SphereCollider>();
        if (triggerCollider != null) { triggerCollider.radius = chaseRange; triggerCollider.isTrigger = true; }

        // Auto-Find Player
        FindPlayerComponents();

        if (jumpscareUI != null) jumpscareUI.SetActive(false);
        if (blackScreen != null) blackScreen.alpha = 0;

        stunCheckCoroutine = StartCoroutine(StunCheckRoutine());
        currentState = State.Patrol;
        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (player == null) { FindPlayerComponents(); return; }

        HandleAudio();
        UpdateStateMachine();
        CheckPlayerDistance();
    }

    void FindPlayerComponents()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerController = playerObj.GetComponent<PlayerController>();
            if (playerController != null) playerCamera = playerController.playerCamera;
        }
    }

    // --- FSM ---
    void UpdateStateMachine()
    {
        switch (currentState)
        {
            case State.Patrol: HandlePatrolState(); break;
            case State.Chase: HandleChaseState(); break;
            case State.Stunned: break; // Ditangani StunRoutine
        }
    }

    void HandlePatrolState()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f) GoToNextPatrolPoint();

        if (isPlayerInChaseRange && !isStunned)
        {
            currentState = State.Chase;
            Debug.Log("Kunti mengejar!");
        }
    }

    void HandleChaseState()
    {
        if (isStunned) return;

        agent.SetDestination(player.position);

        if (!isPlayerInChaseRange)
        {
            currentState = State.Patrol;
            GoToNextPatrolPoint();
            return;
        }

        if (Vector3.Distance(transform.position, player.position) <= attackDistance)
        {
            StartCoroutine(JumpscareSequence());
        }
    }

    // --- STUN MECHANIC ---
    IEnumerator StunCheckRoutine()
    {
        while (true)
        {
            if (currentState == State.Chase && !isStunned && player != null) CheckForStun();
            yield return new WaitForSeconds(stunCheckInterval);
        }
    }

    void CheckForStun()
    {
        if (playerController == null || !playerController.flashlight.enabled) { stunProgressTimer = 0f; return; }

        Vector3 directionToKunti = (transform.position - playerCamera.position).normalized;
        if (Vector3.Dot(playerCamera.forward, directionToKunti) < stunAimThreshold) { stunProgressTimer = 0f; return; }

        RaycastHit hit;
        float dist = Vector3.Distance(playerCamera.position, transform.position);
        if (Physics.Raycast(playerCamera.position, directionToKunti, out hit, dist))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                stunProgressTimer += stunCheckInterval;
                if (stunProgressTimer >= stunTimeRequired) StartCoroutine(StunRoutine());
            }
            else stunProgressTimer = 0f;
        }
        else stunProgressTimer = 0f;
    }

    IEnumerator StunRoutine()
    {
        isStunned = true;
        stunProgressTimer = 0f;
        currentState = State.Stunned;
        agent.isStopped = true;

        if (animator != null) animator.SetBool("isStunned", true); // Animasi Hit
        if (kuntiRenderer != null) kuntiRenderer.material.color = Color.blue; // Visual Feedback
        if (stunSound != null) AudioSource.PlayClipAtPoint(stunSound, transform.position);

        yield return new WaitForSeconds(stunDuration);

        isStunned = false;
        agent.isStopped = false;
        
        if (animator != null) animator.SetBool("isStunned", false); // Kembali ke Run
        if (kuntiRenderer != null) kuntiRenderer.material.color = originalColor;

        // Recovery Logic
        if (isPlayerInChaseRange) currentState = State.Chase;
        else
        {
            currentState = State.Patrol;
            GoToNextPatrolPoint();
        }
    }

    /*
    IEnumerator JumpscareSequence()
    {
        Debug.Log("JUMPSCARE KUNTI!");

        if (playerController != null) playerController.enabled = false;
        agent.isStopped = true;
        this.enabled = false;

        if (warningAudioSource != null) warningAudioSource.Stop();
        if (chaseMusicSource != null) chaseMusicSource.Stop();

        if (jumpscareUI != null) jumpscareUI.SetActive(true);
        if (jumpscareSound != null) AudioSource.PlayClipAtPoint(jumpscareSound, transform.position);

        yield return new WaitForSeconds(5f);
        if (jumpscareUI != null) jumpscareUI.SetActive(false);

        if (blackScreen != null)
        {
            float timer = 0f;
            while (timer < 1f) { timer += Time.deltaTime * 2f; blackScreen.alpha = timer; yield return null; }
            blackScreen.alpha = 1f;
        }

        // TELEPORT
        CharacterController charCtrl = player.GetComponent<CharacterController>();
        if (charCtrl != null) charCtrl.enabled = false;
        
        if (respawnPoint != null) { player.position = respawnPoint.position; player.rotation = respawnPoint.rotation; }
        else Debug.LogError("Respawn Point kosong di Kunti!");

        if (charCtrl != null) charCtrl.enabled = true;

        // Reset Status
        if (playerController != null) { playerController.currentStamina = playerController.maxStamina; playerController.enabled = true; }

        isPlayerInChaseRange = false;
        currentState = State.Patrol;
        agent.isStopped = false;
        GoToNextPatrolPoint();

        if (warningAudioSource != null) warningAudioSource.volume = 0f;
        if (chaseMusicSource != null) chaseMusicSource.volume = 0f;

        if (blackScreen != null)
        {
            float timer = 1f;
            while (timer > 0f) { timer -= Time.deltaTime; blackScreen.alpha = timer; yield return null; }
            blackScreen.alpha = 0f;
        }

        this.enabled = true;
    }
    */

    IEnumerator JumpscareSequence()
    {
        Debug.Log("JUMPSCARE! Player Tertangkap.");

        // 1. KUNCI PERGERAKAN (Freeze)
        // Matikan kontrol pemain & AI biar tidak ada yang gerak saat jumpscare
        if (playerController != null) playerController.enabled = false;
        agent.isStopped = true;
        this.enabled = false; 

        // 2. STOP AUDIO
        if (warningAudioSource != null) warningAudioSource.Stop();
        if (chaseMusicSource != null) chaseMusicSource.Stop();

        // 3. KURANGI NYAWA
        if (Gamemanager.instance != null)
        {
            Gamemanager.instance.ReduceLife();
        }

        // 4. TAMPILKAN JUMPSCARE (Wajah Hantu)
        if (jumpscareUI != null) jumpscareUI.SetActive(true);
        if (jumpscareSound != null) AudioSource.PlayClipAtPoint(jumpscareSound, transform.position);

        // Tunggu durasi kaget (misal 3 detik)
        yield return new WaitForSeconds(3f);
        
        // Matikan gambar jumpscare
        if (jumpscareUI != null) jumpscareUI.SetActive(false);

        // ============ PENGECEKAN NYAWA ============
        bool playerStillAlive = true;
        if (Gamemanager.instance != null && Gamemanager.instance.currentLives <= 0)
        {
            playerStillAlive = false;
        }

        if (playerStillAlive)
        {

            // 5. FADE OUT (Layar Hitam Pelan)
            if (blackScreen != null)
            {
                float timer = 0f;
                while (timer < 1f)
                {
                    timer += Time.deltaTime * 2f;
                    blackScreen.alpha = timer;
                    yield return null;
                }
                blackScreen.alpha = 1f;
            }

            // 6. TELEPORT PLAYER KE MASJID (Respawn Point)
            CharacterController charCtrl = player.GetComponent<CharacterController>();
            if (charCtrl != null) charCtrl.enabled = false; // Matikan CC dulu biar bisa teleport
            
            if (respawnPoint != null)
            {
                player.position = respawnPoint.position;
                player.rotation = respawnPoint.rotation;
            }
            else
            {
                Debug.LogError("Respawn Point belum diisi di Inspector!");
            }

            if (charCtrl != null) charCtrl.enabled = true; // Nyalakan lagi

            // 7. RESET STATUS PLAYER
            if (playerController != null)
            {
                playerController.currentStamina = playerController.maxStamina;
                playerController.enabled = true;
            }

            currentPatrolIndex = 0;

            if (patrolPoints != null && patrolPoints.Length > 0 && patrolPoints[0] != null)
            {
                agent.Warp(patrolPoints[0].position);
                Debug.Log("Setan dikembalikan ke titik patroli awal.");
            }

            // Reset logika AI
            isPlayerInChaseRange = false;
            currentState = State.Patrol;
            agent.isStopped = false;
            
            // Perintahkan jalan ke titik selanjutnya
            GoToNextPatrolPoint();

            // Reset Volume Audio
            if (warningAudioSource != null) warningAudioSource.volume = 0f;
            if (chaseMusicSource != null) chaseMusicSource.volume = 0f;

            // Tahan layar hitam sebentar (biar dramatis)
            yield return new WaitForSeconds(1f);

            // 8. FADE IN (Layar Terang Kembali)
            if (blackScreen != null)
            {
                float timer = 1f;
                while (timer > 0f)
                {
                    timer -= Time.deltaTime; // Fade normal
                    blackScreen.alpha = timer;
                    yield return null;
                }
                blackScreen.alpha = 0f;
            }

            // Nyalakan kembali script AI ini agar hantu bisa beraksi lagi
            this.enabled = true;
        }
        else
        {
            // --- OPSI B: NYAWA HABIS (BAD ENDING) ---
            Debug.Log("GAME OVER PERMANEN");

            // Munculkan Panel Bad Ending
            if (badEndingPanel != null && badEndingCanvasGroup != null)
            {
                badEndingPanel.SetActive(true);
                
                // Fade In Teks "Fajar hilang..."
                float timer = 0f;
                while (timer < 1f)
                {
                    timer += Time.deltaTime * 2f; // Fade pelan (2 detik)
                    badEndingCanvasGroup.alpha = timer;
                    yield return null;
                }
                badEndingCanvasGroup.alpha = 1f;
            }

            // Tunggu biar pemain meratapi nasib
            yield return new WaitForSeconds(4f);

            // Kembali ke Menu
            Time.timeScale = 1f; // Pastikan waktu jalan
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }

    // --- UTILS ---
    void CheckPlayerDistance()
    {
        if (player == null) return;
        isPlayerInChaseRange = (Vector3.Distance(transform.position, player.position) <= chaseRange);
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        // Jika baru mulai (index masih -1), set ke 0
        if (currentPatrolIndex == -1)
        {
            currentPatrolIndex = 0;
        }
        else
        {
            // Cek arah jalan
            if (movingForward)
            {
                currentPatrolIndex++; // Naik (0, 1, 2...)
            }
            else
            {
                currentPatrolIndex--; // Turun (..., 2, 1, 0)
            }

            // Cek Batas Atas (Ujung Akhir Array)
            if (currentPatrolIndex >= patrolPoints.Length)
            {
                movingForward = false; // Ganti arah jadi MUNDUR
                currentPatrolIndex = patrolPoints.Length - 2; // Mundur satu langkah (misal dari 13 jadi 12)
            }
            // Cek Batas Bawah (Awal Array)
            else if (currentPatrolIndex < 0)
            {
                movingForward = true; // Ganti arah jadi MAJU
                currentPatrolIndex = 1; // Maju satu langkah (misal dari 0 jadi 1)
            }
        }

        // Validasi akhir (jaga-jaga biar tidak error out of range)
        currentPatrolIndex = Mathf.Clamp(currentPatrolIndex, 0, patrolPoints.Length - 1);

        if (patrolPoints[currentPatrolIndex] != null)
        {
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    void HandleAudio()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        float warningTarget = (currentState == State.Patrol && dist <= audioCueRange) ? 1f : 0f;
        if (warningTarget > 0 && !warningAudioSource.isPlaying) warningAudioSource.Play();
        warningAudioSource.volume = Mathf.MoveTowards(warningAudioSource.volume, warningTarget, fadeSpeed * Time.deltaTime);
        if (warningAudioSource.volume <= 0.01f && warningTarget == 0) warningAudioSource.Stop();

        float chaseTarget = (currentState == State.Chase && !isStunned) ? 1f : 0f;
        if (chaseTarget > 0 && !chaseMusicSource.isPlaying) chaseMusicSource.Play();
        chaseMusicSource.volume = Mathf.MoveTowards(chaseMusicSource.volume, chaseTarget, fadeSpeed * Time.deltaTime);
        if (chaseMusicSource.volume <= 0.01f && chaseTarget == 0) chaseMusicSource.Stop();
    }

    private void OnTriggerEnter(Collider other) { if (other.transform == player) isPlayerInChaseRange = true; }
    private void OnTriggerExit(Collider other) { if (other.transform == player) isPlayerInChaseRange = false; }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, audioCueRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.magenta; Gizmos.DrawWireSphere(transform.position, attackDistance);
    }

    private void OnDestroy() { if (stunCheckCoroutine != null) StopCoroutine(stunCheckCoroutine); }
}