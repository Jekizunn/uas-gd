using UnityEngine;
using System.Collections; // Diperlukan untuk Coroutine
using System.Collections.Generic; // Diperlukan untuk List

public class MapTracker : MonoBehaviour
{
    [Header("Referensi Objek Player")]
    public Transform playerTransform; 
    public RectTransform playerIconRect;  

    [Header("Referensi Objek Peta")]
    public RectTransform mapBackgroundRect; 
    public GameObject enemyIconPrefab; 

    [Header("Batas Level 3D (Dunia Nyata)")]
    public Vector2 worldMinBounds = new Vector2(-100f, -100f);
    public Vector2 worldMaxBounds = new Vector2(100f, 100f);

    [Header("Pengaturan Radar Setan")]
    public float showDuration = 2f; // Ikon tampil selama 2 detik
    public float hideDuration = 5f; // Ikon hilang selama 5 detik

    // Daftar untuk melacak semua setan dan ikonnya
    private List<Transform> enemyTransforms = new List<Transform>();
    private List<GameObject> enemyIconInstances = new List<GameObject>();

    private Vector2 worldSize;
    private Vector2 mapSize;
    private bool showEnemies = false; // Flag untuk status kedip

    void Start()
    {
        // (Ini bagian "nanti" yang kamu sebutkan)
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        // Hitung ukuran peta
        worldSize = new Vector2(worldMaxBounds.x - worldMinBounds.x, worldMaxBounds.y - worldMinBounds.y);
        mapSize = mapBackgroundRect.rect.size;

        // Cari semua setan dan buatkan ikonnya
        InitializeEnemies();

        // Mulai timer "kedip"
        StartCoroutine(EnemyRadarSweep());
    }

    void InitializeEnemies()
    {
        // Temukan semua objek di scene yang punya tag "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        Debug.Log($"MapTracker menemukan {enemies.Length} setan.");

        foreach (GameObject enemy in enemies)
        {
            // 1. Simpan transform 3D-nya
            enemyTransforms.Add(enemy.transform);

            // 2. Buat ikon UI baru dari prefab
            GameObject newIcon = Instantiate(enemyIconPrefab, mapBackgroundRect);
            newIcon.name = "Icon_" + enemy.name;
            
            // 3. Pastikan anchor-nya di kiri-bawah (sama seperti prefab)
            RectTransform iconRect = newIcon.GetComponent<RectTransform>();
            if (iconRect != null)
            {
                iconRect.anchorMin = new Vector2(0, 0);
                iconRect.anchorMax = new Vector2(0, 0);
            }

            // 4. Simpan ikon baru dan sembunyikan untuk awal
            enemyIconInstances.Add(newIcon);
            newIcon.SetActive(false);
        }
    }

    // Coroutine yang mengatur logika "kedip"
    IEnumerator EnemyRadarSweep()
    {
        // Loop selamanya
        while (true)
        {
            // Tampilkan ikon
            showEnemies = true;
            ToggleEnemyIcons(true);
            yield return new WaitForSeconds(showDuration);

            // Sembunyikan ikon
            showEnemies = false;
            ToggleEnemyIcons(false);
            yield return new WaitForSeconds(hideDuration);
        }
    }

    // Fungsi bantu untuk menyalakan/mematikan semua ikon
    void ToggleEnemyIcons(bool state)
    {
        foreach (GameObject icon in enemyIconInstances)
        {
            if (icon != null) // Cek jika ikonnya mungkin sudah hancur
            {
                icon.SetActive(state);
            }
        }
    }

    void Update()
    {
        // --- Update Player Icon (selalu update) ---
        if (playerTransform != null && playerIconRect != null)
        {
            playerIconRect.anchoredPosition = ConvertWorldToMapPosition(playerTransform.position);
        }

        // --- Update Enemy Icons (hanya jika sedang dalam fase "tampil") ---
        if (showEnemies)
        {
            UpdateEnemyIconPositions();
        }
    }

    void UpdateEnemyIconPositions()
    {
        for (int i = 0; i < enemyTransforms.Count; i++)
        {
            // Cek jika setan atau ikonnya sudah hancur (misal Kunti di-stun/mati)
            if (enemyTransforms[i] == null || enemyIconInstances[i] == null)
            {
                continue; // Lewati jika sudah hancur
            }

            // Ambil posisi 3D setan
            Vector3 enemyPos3D = enemyTransforms[i].position;
            
            // Konversi dan terapkan ke ikon UI 2D
            RectTransform iconRect = enemyIconInstances[i].GetComponent<RectTransform>();
            iconRect.anchoredPosition = ConvertWorldToMapPosition(enemyPos3D);
        }
    }

    // Fungsi bantu untuk konversi posisi 3D ke 2D
    Vector2 ConvertWorldToMapPosition(Vector3 worldPosition)
    {
        float percentX = Mathf.InverseLerp(worldMinBounds.x, worldMaxBounds.x, worldPosition.x);
        float percentY = Mathf.InverseLerp(worldMinBounds.y, worldMaxBounds.y, worldPosition.z); // Ingat, Y peta adalah Z dunia

        return new Vector2(percentX * mapSize.x, percentY * mapSize.y);
    }
}