using UnityEngine;
using UnityEngine.UI;

public class EdgePing : MonoBehaviour
{
    public NoteManager manager;

    RectTransform rect;
    Image img;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        img = GetComponent<Image>();
    }

    void Update()
    {
        if (manager == null)
            return;

        Transform target = manager.CurrentNoteTarget();

        if (target == null)
        {
            img.enabled = false;
            return;
        }

        Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position);

        bool offScreen =
            screenPos.x <= 0 ||
            screenPos.x >= Screen.width ||
            screenPos.y <= 0 ||
            screenPos.y >= Screen.height;

        if (offScreen)
        {
            img.enabled = true;

            float x = Mathf.Clamp(screenPos.x, 40, Screen.width - 40);
            float y = Mathf.Clamp(screenPos.y, 40, Screen.height - 40);

            rect.position = new Vector2(x, y);
        }
        else
        {
            img.enabled = false;
        }
    }
}
