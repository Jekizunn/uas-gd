using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // ✨ PENTING: Wajib ada untuk pindah scene

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject mainMenuPanel;
    public GameObject pengaturanPanel;
    public GameObject kontrolPanel;
    public GameObject canvasMainMenu;
    public GameObject canvasCutscene;

    [Header("Fading Scripts")]
    [SerializeField] private FadingScript fadingScriptMainMenu;
    [SerializeField] private FadingScript fadingScriptCutscene;

    [Header("Audio & Settings")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float cutsceneDuration = 48f; 
    [SerializeField] private string gameplaySceneName = "MainGame"; 

    // Pastikan waktu berjalan normal saat menu mulai (jaga-jaga kalau dari pause/game over)
    void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None; 
        
        Cursor.visible = true;
    }

    public void SwitchToCanvasCutscene()
    {
        Debug.Log("1. Tombol Mulai Ditekan! Memulai Coroutine..."); // CCTV 1
        StartCoroutine(FadeOutAndSwitch());
    }

    private IEnumerator FadeOutAndSwitch()
    {
        Debug.Log("2. Coroutine Dimulai. Memulai Fade Out Musik & Visual..."); // CCTV 2
        
        if (fadingScriptMainMenu == null) 
            Debug.LogError("GAWAT! Fading Script Main Menu KOSONG/NULL!"); // Cek Error
        
        StartCoroutine(FadeOutMusic());
        fadingScriptMainMenu.FadeOut();

        Debug.Log("3. Menunggu Fade Out Visual..."); // CCTV 3
        yield return new WaitForSeconds(fadingScriptMainMenu.fadeDuration);

        Debug.Log("4. Fade Selesai. Mematikan Canvas Menu..."); // CCTV 4
        
        // --- TITIK KRITIS: DISINI BIASANYA SCRIPT MATI ---
        canvasMainMenu.SetActive(false); 
        canvasCutscene.SetActive(true);
        
        Debug.Log("5. Canvas Diganti. Memulai Timer Cutscene..."); // CCTV 5
        fadingScriptCutscene.FadeIn();

        float timer = 0f;
        while (timer < cutsceneDuration)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log(">>> Spasi Ditekan (SKIP) <<<"); // CCTV Skip
                break; 
            }
            timer += Time.deltaTime;
            yield return null; 
        }

        Debug.Log("6. Pindah Scene sekarang ke: " + gameplaySceneName); // CCTV 6
        SceneManager.LoadScene(gameplaySceneName);
    }

    private IEnumerator FadeOutMusic()
    {
        if (musicSource == null) yield break;

        float startVolume = musicSource.volume;
        float targetVolume = 0f;
        float fadeDuration = 2f; 
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            musicSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        musicSource.volume = targetVolume;
        musicSource.Stop(); 
    }

    // --- Fungsi Panel Lainnya (Tetap Sama) ---

    public void SwitchToCanvasMainMenu()
    {
        canvasCutscene.SetActive(false);
        canvasMainMenu.SetActive(true);
    }

    public void ShowPengaturanPanel()
    {
        mainMenuPanel.SetActive(false);
        pengaturanPanel.SetActive(true);
    }

    public void ShowKontrolPanel()
    {
        mainMenuPanel.SetActive(false);
        kontrolPanel.SetActive(true);
    }

    public void ShowMainMenuPanelFromKontrol()
    {
        kontrolPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void ShowMainMenuPanel()
    {
        pengaturanPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void Exit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}