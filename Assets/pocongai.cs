using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class PocongAI : MonoBehaviour
{
    [Header("Komponen Utama")]
    private NavMeshAgent agent;
    public Transform player;
    public PlayerController playerController;

    // FSM
    private enum State { Patrol, Chase }
    private State currentState;

    [Header("Pengaturan Jarak")]
    public float chaseRange = 15f;
    public float audioCueRange = 25f;
    public float attackDistance = 2f;

    [Header("Pengaturan Patroli")]
    public Transform[] patrolPoints;
    private int currentPatrolIndex = -1; // Mulai dari -1
    private bool movingForward = true;   // ✨ TAMBAHAN: Arah patroli (Maju/Mundur)

    [Header("Pengaturan Respawn")]
    public Transform respawnPoint;

    [Header("Pengaturan Audio")]
    public AudioClip warningSound; 
    public AudioSource warningAudioSource; 
    public AudioClip chaseMusic; 
    public AudioSource chaseMusicSource;
    public float fadeSpeed = 0.5f;

    [Header("Pengaturan Jumpscare")]
    public GameObject jumpscareUI; 
    public AudioClip jumpscareSound;
    public CanvasGroup blackScreen;

    [Header("Bad Ending")]
    public GameObject badEndingPanel; // Slot untuk Panel yang baru kita buat
    public CanvasGroup badEndingCanvasGroup;

    // Internal Variables
    private bool isPlayerInChaseRange = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (warningAudioSource != null) { warningAudioSource.clip = warningSound; warningAudioSource.loop = true; warningAudioSource.playOnAwake = false; warningAudioSource.volume = 0; }
        if (chaseMusicSource != null) { chaseMusicSource.clip = chaseMusic; chaseMusicSource.loop = true; chaseMusicSource.playOnAwake = false; chaseMusicSource.volume = 0; }

        SphereCollider triggerCollider = GetComponent<SphereCollider>();
        if (triggerCollider != null) { triggerCollider.radius = chaseRange; triggerCollider.isTrigger = true; }

        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        if (playerController == null) playerController = player.GetComponent<PlayerController>();

        if (jumpscareUI != null) jumpscareUI.SetActive(false);
        if (blackScreen != null) blackScreen.alpha = 0;

        currentState = State.Patrol;
        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (player == null) return;
        HandleAudio();
        UpdateStateMachine();
        CheckPlayerDistance();
    }

    void UpdateStateMachine()
    {
        switch (currentState)
        {
            case State.Patrol: HandlePatrolState(); break;
            case State.Chase: HandleChaseState(); break;
        }
    }

    void HandlePatrolState()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f) GoToNextPatrolPoint();
        
        if (isPlayerInChaseRange && !playerController.mapPanel.activeSelf)
        {
            currentState = State.Chase;
            Debug.Log("Pocong mulai mengejar!");
        }
    }

    void HandleChaseState()
    {
        if (playerController.mapPanel.activeSelf)
        {
            currentState = State.Patrol;
            GoToNextPatrolPoint();
            return;
        }

        if (!isPlayerInChaseRange)
        {
            currentState = State.Patrol;
            GoToNextPatrolPoint();
            return;
        }

        agent.SetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) <= attackDistance)
        {
            StartCoroutine(JumpscareSequence());
        }
    }

    // ✨ LOGIKA PATROLI BOLAK-BALIK (PING-PONG)
    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        if (currentPatrolIndex == -1)
        {
            currentPatrolIndex = 0;
        }
        else
        {
            // Cek arah jalan
            if (movingForward)
            {
                currentPatrolIndex++; // Naik (0 -> 1 -> 2)
            }
            else
            {
                currentPatrolIndex--; // Turun (2 -> 1 -> 0)
            }

            // Cek Batas Atas (Ujung Akhir)
            if (currentPatrolIndex >= patrolPoints.Length)
            {
                movingForward = false; // Ganti arah jadi MUNDUR
                currentPatrolIndex = patrolPoints.Length - 2; 
            }
            // Cek Batas Bawah (Awal)
            else if (currentPatrolIndex < 0)
            {
                movingForward = true; // Ganti arah jadi MAJU
                currentPatrolIndex = 1; 
            }
        }

        currentPatrolIndex = Mathf.Clamp(currentPatrolIndex, 0, patrolPoints.Length - 1);

        if (patrolPoints[currentPatrolIndex] != null)
        {
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    /*
    IEnumerator JumpscareSequence()
    {
        Debug.Log("JUMPSCARE POCONG!");

        if (playerController != null) playerController.enabled = false;
        agent.isStopped = true;
        this.enabled = false;

        if (warningAudioSource != null) warningAudioSource.Stop();
        if (chaseMusicSource != null) chaseMusicSource.Stop();

        if (jumpscareUI != null) jumpscareUI.SetActive(true);
        if (jumpscareSound != null) AudioSource.PlayClipAtPoint(jumpscareSound, transform.position);

        yield return new WaitForSeconds(3f);
        if (jumpscareUI != null) jumpscareUI.SetActive(false);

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

        // -- TELEPORT --
        CharacterController charCtrl = player.GetComponent<CharacterController>();
        if (charCtrl != null) charCtrl.enabled = false;
        
        if (respawnPoint != null)
        {
            player.position = respawnPoint.position;
            player.rotation = respawnPoint.rotation;
        }
        else Debug.LogError("Respawn Point belum diisi di Inspector Pocong!");

        if (charCtrl != null) charCtrl.enabled = true;

        // Reset Player
        if (playerController != null)
        {
            playerController.currentStamina = playerController.maxStamina;
            playerController.enabled = true;
        }

        // Reset AI
        isPlayerInChaseRange = false;
        currentState = State.Patrol;
        agent.isStopped = false;
        GoToNextPatrolPoint(); // Ini akan cari titik patroli terdekat/selanjutnya
        
        if (warningAudioSource != null) warningAudioSource.volume = 0f;
        if (chaseMusicSource != null) chaseMusicSource.volume = 0f;

        // Tahan layar hitam sebentar (opsional, biar dramatis)
        yield return new WaitForSeconds(2f);

        if (blackScreen != null)
        {
            float timer = 1f;
            while (timer > 0f)
            {
                timer -= Time.deltaTime * 0.5f; // Fade in pelan
                blackScreen.alpha = timer;
                yield return null;
            }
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

    void CheckPlayerDistance()
    {
        if (player == null) return;
        isPlayerInChaseRange = (Vector3.Distance(transform.position, player.position) <= chaseRange);
    }

    void HandleAudio()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        float warningTarget = (currentState == State.Patrol && dist <= audioCueRange) ? 1f : 0f;
        if (warningTarget > 0 && !warningAudioSource.isPlaying) warningAudioSource.Play();
        warningAudioSource.volume = Mathf.MoveTowards(warningAudioSource.volume, warningTarget, fadeSpeed * Time.deltaTime);
        if (warningAudioSource.volume <= 0.01f && warningTarget == 0) warningAudioSource.Stop();

        float chaseTarget = (currentState == State.Chase) ? 1f : 0f;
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
}