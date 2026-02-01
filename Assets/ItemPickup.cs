using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public enum ItemType { Gasoline, Fuse }
    
    [Header("Pengaturan Item")]
    public ItemType type; 
    public AudioClip pickupSound;
    public GameObject pickupEffect; // Partikel saat diambil

    [Header("Efek Visual (Blink)")]
    public Light targetLight;         // Slot untuk cahaya
    public Color lightColor = Color.yellow;
    public float minIntensity = 0.5f;
    public float maxIntensity = 2.0f;
    public float blinkSpeed = 2.0f;

   void Start()
    {
        // --- SETUP CAHAYA OTOMATIS ---
        if (targetLight == null)
        {
            targetLight = GetComponent<Light>();
        }

        // Jika tidak ada, buat baru secara otomatis
        if (targetLight == null)
        {
            targetLight = gameObject.AddComponent<Light>();
            targetLight.type = LightType.Point;
            targetLight.range = 3f;
        }

        // --- MATIKAN BAYANGAN ---
        targetLight.shadows = LightShadows.None;

        // Set warna otomatis berdasarkan tipe item
        if (type == ItemType.Gasoline)
            targetLight.color = Color.yellow;
        else
            targetLight.color = Color.cyan;
    }


    void Update()
    {
        // --- LOGIKA KEDIP-KEDIP ---
        if (targetLight != null)
        {
            // Rumus PingPong untuk naik-turun nilai secara halus
            float t = Mathf.PingPong(Time.time * blinkSpeed, 1f);
            targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PickUp();
        }
    }

    void PickUp()
    {
        // 1. Lapor ke ObjectiveManager
        if (type == ItemType.Gasoline)
        {
            Gamemanager.instance.CollectFuel();
            Debug.Log("Mengambil Bensin");
        }
        else if (type == ItemType.Fuse)
        {
            Gamemanager.instance.CollectFuse();
            Debug.Log("Mengambil Sekering");
        }

        // 2. Audio
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }

        // 3. Partikel
        if (pickupEffect != null)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
        }

        // 4. Hancurkan (Lampu juga akan ikut hancur karena menempel di object ini)
        Destroy(gameObject);
    }
}