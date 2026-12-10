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

    public bool horizontal;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        if(auto)
        {
            swayHigh = horizontal ? (rectTransform.anchoredPosition.x + maxdelta): (rectTransform.anchoredPosition.y + maxdelta);
            swayLow = horizontal ? (rectTransform.anchoredPosition.x - maxdelta) : (rectTransform.anchoredPosition.y - maxdelta);
        }

        offset = Random.Range(0,1f);
    }


    void Update()
    {
        float time = (Time.time * speed) + offset;

        bool up = (time % 1) > 0.5f;

        float target = Mathf.SmoothStep(swayHigh, swayLow, up ? 1f - (time % 1f) : (time % 1f));

        Vector2 pos = rectTransform.anchoredPosition;

        if(horizontal)
            pos.x = Mathf.Lerp(pos.x, target, Time.deltaTime * 4);
        else
            pos.y = Mathf.Lerp(pos.y, target, Time.deltaTime * 4);

        rectTransform.anchoredPosition = pos;
    }
}
