using UnityEngine;

public class Floating : MonoBehaviour
{
    public float swayHigh = -150;
    public float swayLow = -200;

    public bool auto;
    public float maxdelta;
    RectTransform rectTransform;
    float offset;
    public float speed;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        if(auto)
        {
            swayHigh = rectTransform.anchoredPosition.y + maxdelta;
            swayLow = rectTransform.anchoredPosition.y - maxdelta;
        }

        offset = Random.Range(0,1f);
    }


    void Update()
    {
        float time = (Time.time * speed) + offset;

        bool up = (time % 1) > 0.5f;

        float target = Mathf.SmoothStep(swayHigh, swayLow, up ? 1f - (time % 1f) : (time % 1f));

        Vector2 pos = rectTransform.anchoredPosition;

        pos.y = Mathf.Lerp(pos.y, target, Time.deltaTime * 4);

        rectTransform.anchoredPosition = pos;
    }
}
