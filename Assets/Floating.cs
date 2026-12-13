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
    public bool normalTransform;
    Transform normalTransformRef;

    Vector2 Position
    {
        get => normalTransform ? (Vector2)normalTransformRef.localPosition : rectTransform.anchoredPosition;
        set
        {
            if(normalTransform)
                normalTransformRef.localPosition = new Vector3(value.x, value.y, normalTransformRef.localPosition.z);
            else
                rectTransform.anchoredPosition = value;
        }
    }

    void Start()
    {
        if(normalTransform)
            normalTransformRef = transform;
        else
            rectTransform = GetComponent<RectTransform>();

        if(auto)
        {
            swayHigh = horizontal ? (Position.x + maxdelta) : (Position.y + maxdelta);
            swayLow = horizontal ? (Position.x - maxdelta) : (Position.y - maxdelta);
        }

        offset = Random.Range(0,1f);
    }


    void Update()
    {
        float time = (Time.time * speed) + offset;

        bool up = (time % 1) > 0.5f;

        float target = Mathf.SmoothStep(swayHigh, swayLow, up ? 1f - (time % 1f) : (time % 1f));

        Vector2 pos = Position;

        if(horizontal)
            pos.x = Mathf.Lerp(pos.x, target, Time.deltaTime * 4);
        else
            pos.y = Mathf.Lerp(pos.y, target, Time.deltaTime * 4);

        Position = pos;
    }
}
