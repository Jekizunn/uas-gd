using UnityEngine;
using UnityEngine.SceneManagement; // Penting untuk Restart/Quit

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuUI;

    // Status game (bisa diakses script lain jika perlu)
    public static bool isPaused = false;

    void Update()
    {
        // Deteksi tombol ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        AudioListener.pause = false; 

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        // 1. PENTING: Kembalikan waktu ke normal dulu!
        Time.timeScale = 1f; 
        
        // 2. Pastikan Audio nyala lagi (kalau tadi di-pause)
        AudioListener.pause = false;

        // 3. Baru reload scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitGame()
    {
        Debug.Log("Keluar dari Game...");
        Application.Quit();
    }
}