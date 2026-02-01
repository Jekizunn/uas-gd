using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler,IPointerExitHandler
{
    public AudioClip hoverSound;
    private AudioSource audioSource;
    private Text buttonText;

    private Color originalColor;
    public Color hoverColor=Color.white;

    // Start is called before the first frame update
    void Start()
    {
        audioSource=GetComponent<AudioSource>();
        buttonText=GetComponentInChildren<Text>();

        originalColor=buttonText.color;
    }

    public void OnPointerEnter(PointerEventData eventData){
        if(hoverSound!=null&&audioSource!=null){
            audioSource.PlayOneShot(hoverSound);
        }

        buttonText.color=hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData){
        buttonText.color=originalColor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
