using UnityEngine;
using TMPro;

public class FadeInText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float fadeSpeed = 1f;

    float alpha = 0f;

    void Update()
    {
        if (alpha < 1)
        {
            alpha += Time.deltaTime * fadeSpeed;

            Color c = text.color;
            c.a = alpha;
            text.color = c;
        }
    }
}