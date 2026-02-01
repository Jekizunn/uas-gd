using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class endingmanager : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    public string nextSceneName = "MainMenu"; // Nama scene menu utama

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();

        // Daftarkan fungsi "OnVideoEnd" agar dipanggil saat video selesai
        videoPlayer.loopPointReached += OnVideoEnd; 
        
        // Pastikan waktu berjalan (karena kita datang dari gameplay yang mungkin TimeScale=0)
        Time.timeScale = 1f; 
    }

    // Fungsi ini otomatis jalan saat video habis durasinya
    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video Selesai. Kembali ke Menu.");
        SceneManager.LoadScene(nextSceneName);
    }

    // Opsional: Tekan Spasi untuk skip
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}