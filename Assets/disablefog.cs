using UnityEngine;

public class DisableFog : MonoBehaviour
{
    void OnPreRender()
    {
        // Matikan fog sebelum kamera ini merender
        RenderSettings.fog = false;
    }

    void OnPostRender()
    {
        // (Opsional) Nyalakan lagi setelah render selesai 
        // agar tidak mengganggu scene lain jika pakai additive loading
        // RenderSettings.fog = true; 
    }

    void Start()
    {
        // Cara paling kasar tapi efektif: Matikan total saat scene ini mulai
        RenderSettings.fog = false;
    }
}