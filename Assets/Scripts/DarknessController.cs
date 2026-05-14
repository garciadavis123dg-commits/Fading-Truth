using UnityEngine;

public class DarknessController : MonoBehaviour
{
    public RectTransform topDark;
    public RectTransform bottomDark;
    public RectTransform leftDark;
    public RectTransform rightDark;

    private float currentSize = 0f;
    public float increaseAmount = 40f; 

    public void CloseIn()
    {
        currentSize += increaseAmount;

        topDark.sizeDelta = new Vector2(0, currentSize);
        bottomDark.sizeDelta = new Vector2(0, currentSize);
        leftDark.sizeDelta = new Vector2(currentSize, 0);
        rightDark.sizeDelta = new Vector2(currentSize, 0);
    }
}