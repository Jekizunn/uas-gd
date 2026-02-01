using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class TutorialManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tutorialPanel; 
    public Image tutorialImage;     
    public TextMeshProUGUI tutorialText; 
    public TextMeshProUGUI pageIndicator; 

    [Header("Data Tutorial")]
    public Sprite[] guideImages; 
    [TextArea] 
    public string[] guideTexts;  

    [Header("Setup")]
    public MonoBehaviour playerScript; 

    private int currentIndex = 0;
    private bool isTutorialActive = false;
    private float previousTimeScale = 1f; 

    void Start()
    {
        OpenTutorial();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            if (isTutorialActive)
                CloseTutorial();
            else
                OpenTutorial();
        }

        if (isTutorialActive)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                NextSlide();
            }
        }
    }

    public void OpenTutorial()
    {
        if (isTutorialActive) return; 

        isTutorialActive = true;
        currentIndex = 0; 
        tutorialPanel.SetActive(true);
        
        previousTimeScale = Time.timeScale; 
        Time.timeScale = 0f; 
        AudioListener.pause = true; 

        if (playerScript != null) playerScript.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        UpdateSlideUI();
    }

    void CloseTutorial()
    {
        isTutorialActive = false;
        tutorialPanel.SetActive(false);

        Time.timeScale = previousTimeScale; 
        AudioListener.pause = false;

        if (playerScript != null) playerScript.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void NextSlide()
    {
        currentIndex++;

        if (currentIndex < guideImages.Length)
        {
            UpdateSlideUI(); 
        }
        else
        {
            CloseTutorial(); 
        }
    }

    void UpdateSlideUI()
    {
        if (guideImages.Length > currentIndex) 
            tutorialImage.sprite = guideImages[currentIndex];
        
        if (guideTexts.Length > currentIndex)
            tutorialText.text = guideTexts[currentIndex];
            
        if (pageIndicator != null)
            pageIndicator.text = $"{currentIndex + 1}/{guideImages.Length}";
    }
}