using UnityEngine;

public class Note : MonoBehaviour, Interactable
{
    [TextArea]
    public string noteText;

    public NoteManager manager;

    public void Interact()
    {
        if (NoteUI.Instance == null)
        {
            Debug.LogError("NoteUI Instance is NULL");
            return;
        }

        if (!NoteUI.Instance.IsOpen())
        {
            NoteUI.Instance.Show(noteText);

            DarknessController dark = FindFirstObjectByType<DarknessController>();
            if (dark != null)
                dark.CloseIn();

            if (VisionSystem.Instance != null)
                VisionSystem.Instance.ShrinkVision();
        }
    }



    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerInteraction>()
                 .SetInteractable(this);

            

            NoteUI.Instance.ShowPrompt();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerInteraction>()
                 .ClearInteractable(this);

            NoteUI.Instance.HidePrompt();
        }
    }
}