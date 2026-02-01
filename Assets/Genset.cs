using UnityEngine;
using UnityEngine.UI;

public class Generator : MonoBehaviour
{
    [Header("Settings")]
    public float timeToStart = 4.0f;
    private float interactionProgress = 0f;

    [Header("UI")]
    public GameObject interactionPrompt; // Panel/Text [Tahan E]
    public Slider progressBar; 

    [Header("Audio")]
    public AudioSource generatorSource; // Drag komponen AudioSource di sini
    public AudioClip crankSound;  // Suara starter (looping)
    public AudioClip startSound;  // Suara mesin berhasil nyala (sekali)

    private bool playerInRange = false;
    private bool isFinished = false; // Biar ga bisa dinyalakan 2x

    void Start()
    {
        // Setup awal Audio Source agar siap
        if (generatorSource != null)
        {
            generatorSource.playOnAwake = false;
            generatorSource.loop = true; // Starter biasanya looping
        }
    }

    void Update()
    {
        // Jika sudah selesai, jangan jalankan logika lagi
        if (isFinished) return;

        if (playerInRange && Gamemanager.instance.AreAllObjectivesComplete())
        {
            interactionPrompt.SetActive(true);

            // --- LOGIKA TAHAN E ---
            if (Input.GetKey(KeyCode.E))
            {
                interactionProgress += Time.deltaTime;
                
                // Tampilkan & Update Progress Bar
                if(progressBar != null)
                {
                    progressBar.gameObject.SetActive(true);
                    progressBar.value = interactionProgress / timeToStart;
                }

                // AUDIO START
                if (generatorSource != null && !generatorSource.isPlaying)
                {
                    generatorSource.clip = crankSound;
                    generatorSource.Play();
                }

                // Cek Kemenangan
                if (interactionProgress >= timeToStart)
                {
                    WinGame();
                }
            }
            // --- LOGIKA LEPAS E ---
            else
            {
                ResetInteraction();
            }
        }
        else
        {
            interactionPrompt.SetActive(false);
            ResetInteraction();
        }
    }

    void ResetInteraction()
    {
        // Reset angka progress
        interactionProgress = 0f;
        
        // Sembunyikan Bar
        if(progressBar != null) progressBar.gameObject.SetActive(false);

        // 🔇 AUDIO STOP: Hentikan suara starter
        if (generatorSource != null && generatorSource.isPlaying)
        {
            generatorSource.Stop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            ResetInteraction(); // Pastikan suara mati kalau player kabur
        }
    }

    void WinGame()
    {
        Debug.Log("MENANG! Genset Nyala!");
        isFinished = true; // Kunci biar ga bisa diulang

        // 1. Matikan UI
        if (interactionPrompt != null) interactionPrompt.SetActive(false);
        if (progressBar != null) progressBar.gameObject.SetActive(false);

        // 2. Matikan suara starter
        if (generatorSource != null) generatorSource.Stop();

        // 3. Mainkan suara genset berhasil nyala (Brrrrmmm!)
        // Pakai PlayClipAtPoint agar tetap bunyi meskipun objek ini kita matikan/ubah
        if (startSound != null)
        {
            AudioSource.PlayClipAtPoint(startSound, transform.position);
        }

        // 4. Logika Menang (Panggil GameManager / Cutscene)
        

        if (startSound != null) AudioSource.PlayClipAtPoint(startSound, transform.position);

        Invoke("LoadEndingScene", 2f);
    }

    void LoadEndingScene()
    {
        // Pastikan nama scene sesuai dengan yang kamu buat di Tahap 1
        UnityEngine.SceneManagement.SceneManager.LoadScene("winscene");
    }
}