using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager instance;

    [Header("Target Misi")]
    public int maxFuel = 2; 
    public int maxFuse = 2; 

    [Header("Status Saat Ini (Read Only)")]
    public int currentFuel = 0;
    public int currentFuse = 0;

    [Header("Sistem Nyawa")]
    public int maxLives = 7;
    public int currentLives;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        currentLives = maxLives;
        RefreshUI();
    }

    public void CollectFuel()
    {
        currentFuel++;
        RefreshUI();
        CheckCompletion();
    }

    public void CollectFuse()
    {
        currentFuse++;
        RefreshUI();
        CheckCompletion();
    }

    void CheckCompletion()
    {
        if (currentFuel >= maxFuel && currentFuse >= maxFuse)
        {
            Debug.Log("Semua barang terkumpul! Pergi ke Genset!");
        }
    }

    void RefreshUI()
    {
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateFuelUI(currentFuel, maxFuel);
            UIManager.instance.UpdateFuseUI(currentFuse, maxFuse);
        }
    }

    public bool AreAllObjectivesComplete()
    {
        return currentFuel >= maxFuel && currentFuse >= maxFuse;
    }

    public void ReduceLife()
    {
        currentLives--;
        Debug.Log("Sisa Nyawa: " + currentLives);
    }
}