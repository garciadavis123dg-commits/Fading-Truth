using UnityEngine;

public class VisionSystem : MonoBehaviour
{
    public static VisionSystem Instance;

    [SerializeField] RectTransform circleHole;

    [SerializeField] float shrinkAmount = 100f;

    void Awake()
    {
        Instance = this;
    }

    public void ShrinkVision()
    {
        Vector2 size = circleHole.sizeDelta;

        size -= Vector2.one * shrinkAmount;
        size = new Vector2(
            Mathf.Max(size.x, 100f),
            Mathf.Max(size.y, 100f)
        );

        circleHole.sizeDelta = size;
    }
}