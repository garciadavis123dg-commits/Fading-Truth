using UnityEngine;

public class NotePingUI : MonoBehaviour
{
    public NoteManager manager;

    void Update()
    {
        if (manager == null) return;

        Transform target = manager.CurrentNoteTarget();

        if (target == null)
        {
            gameObject.SetActive(false);
            return;
        }

        Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position);

        bool isVisible =
            screenPos.z > 0 &&
            screenPos.x > 0 && screenPos.x < Screen.width &&
            screenPos.y > 0 && screenPos.y < Screen.height;

        if (isVisible)
        {
            gameObject.SetActive(true);
            transform.position = screenPos;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
