using UnityEngine;
using TMPro;

public class NoteUI : MonoBehaviour
{
    public static NoteUI Instance;

    [Header("Note Panel")]
    [SerializeField] GameObject panel;
    [SerializeField] TextMeshProUGUI noteText;

    [Header("Interact Prompt")]
    [SerializeField] GameObject interactPrompt;

    bool isOpen;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }


    public void Show(string text)
    {
        panel.SetActive(true);
        noteText.text = text;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        isOpen = true;
        Time.timeScale = 0f;
    }

    public void Hide()
    {
        panel.SetActive(false);
        isOpen = false;
        Time.timeScale = 1f;
    }

    public bool IsOpen()
    {
        return isOpen;
    }

    public void ShowPrompt()
    {
        if (!isOpen && interactPrompt != null)
            interactPrompt.SetActive(true);
    }

    public void HidePrompt()
    {
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }
}