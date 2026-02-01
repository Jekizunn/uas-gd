using UnityEngine;
using UnityEngine.UI; 

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("Tempat Menampilkan Gambar (UI Image)")]
    public Image fuelDisplay; 
    public Image fuseDisplay; 
    public Image generatorIcon; 

    [Header("UI Text Hint")]
    public Text hintText; // DRAG Text UI kamu ke sini di Inspector
    public string pesanAwal = "Cari sekering dan bensin";
    public string pesanAkhir = "Cari dan nyalakan generator";

    [Header("Album Gambar (Sprite Assets)")]
    public Sprite[] fuelSprites; 
    public Sprite[] fuseSprites;

    [Header("Status Genset")]
    public Sprite generatorOffSprite; 
    public Sprite generatorOnSprite; 

    // Variabel pengecek status kelengkapan
    private bool isFuelComplete = false;
    private bool isFuseComplete = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Set tulisan awal saat game mulai
        if (hintText != null)
        {
            hintText.text = pesanAwal;
        }
    }

    public void UpdateFuelUI(int current, int max)
    {
        // 1. Update Gambar
        if (current < fuelSprites.Length)
        {
            fuelDisplay.sprite = fuelSprites[current];
        }

        // 2. Cek apakah bensin sudah full
        if (current >= max)
        {
            isFuelComplete = true;
            CekKelengkapanObjektif(); // Cek apakah fuse juga sudah selesai
        }
    }

    public void UpdateFuseUI(int current, int max)
    {
        // 1. Update Gambar
        if (current < fuseSprites.Length)
        {
            fuseDisplay.sprite = fuseSprites[current];
        }

        // 2. Cek apakah sekering sudah full
        if (current >= max)
        {
            isFuseComplete = true;
            CekKelengkapanObjektif(); // Cek apakah fuel juga sudah selesai
        }
    }

    // Fungsi baru untuk mengecek kedua syarat
    void CekKelengkapanObjektif()
    {
        // Jika Bensin LENGKAP -DAN- Sekering LENGKAP
        if (isFuelComplete && isFuseComplete)
        {
            if (hintText != null)
            {
                hintText.text = pesanAkhir; // Ubah teks jadi "Cari dan nyalakan generator"
            }
        }
    }

    public void UpdateGeneratorUI(bool isOn)
    {
        if (generatorIcon != null)
        {
            generatorIcon.color = isOn ? Color.white : Color.gray; 
            
            if (isOn && generatorOnSprite != null) 
                generatorIcon.sprite = generatorOnSprite;
        }
    }
}