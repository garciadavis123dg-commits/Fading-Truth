using UnityEngine;

public class PingEffect : MonoBehaviour
{
    public float pulseSpeed = 2f;
    public float pulseSize = 0.3f;

    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        float scale = 1 + Mathf.Sin(Time.time * pulseSpeed) * pulseSize;
        transform.localScale = startScale * scale;
    }
}