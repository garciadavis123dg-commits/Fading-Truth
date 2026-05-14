using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    Interactable currentInteractable;

    public void SetInteractable(Interactable interactable)
    {
        currentInteractable = interactable;
    }

    public void ClearInteractable(Interactable interactable)
    {
        if (currentInteractable == interactable)
            currentInteractable = null;
    }

    public void TryInteract()
    {
        if (NoteUI.Instance != null && NoteUI.Instance.IsOpen())
        {
            NoteUI.Instance.Hide();

            if (currentInteractable is Note note) 
            {
                note.manager.ActivateNextNote();
            }
            return;
        }

        currentInteractable?.Interact();
    }
}