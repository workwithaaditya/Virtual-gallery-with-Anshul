using UnityEngine;
using TMPro; // TextMeshPro ke liye

public class ArtInteraction : MonoBehaviour
{
    public string description;
    public TMP_Text descriptionText; // Link this to a TextMeshPro Text on Canvas
    public AudioClip soundEffect;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        // Agar Text assigned hai, initially hide kar do
        if (descriptionText != null)
            descriptionText.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DisplayDescription();
            PlaySound();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player bahar gaya toh text hide kar do
            if (descriptionText != null)
                descriptionText.enabled = false;
        }
    }

    private void DisplayDescription()
    {
        // Text UI par show karte hain
        if (descriptionText != null)
        {
            descriptionText.text = description;
            descriptionText.enabled = true;
        }

        // Console me bhi log kar do (optional)
        Debug.Log(description);
    }

    private void PlaySound()
    {
        if (soundEffect != null)
            audioSource.PlayOneShot(soundEffect);
    }
}
