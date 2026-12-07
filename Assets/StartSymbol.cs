using UnityEngine;
using UnityEngine.Events;

public class StartSymbol : MonoBehaviour
{
    public UnityEvent onClick;
    public bool showing;
    public RectTransform rectTransform;

    public float swayHigh = -150;
    public float swayLow = -200;
    public float down = -500;


    public void Click()
    {
        onClick.Invoke();
    }

    void Update()
    {
        float target = 0;

        if(showing)
        {
            bool up = (Time.time % 1) > 0.5f;
            target = Mathf.SmoothStep(swayHigh, swayLow, up ? 0.5f - (Time.time % 0.5f) : (Time.time % 0.5f));
        }
        else
        {
            target = Mathf.SmoothStep(rectTransform.anchoredPosition.y, down, Time.time % 1);
        }

        Vector2 pos = rectTransform.anchoredPosition;

        pos.y = Mathf.Lerp(pos.y, target, Time.deltaTime * 4);

        rectTransform.anchoredPosition = pos;
    }

    void Start()
    {
        Vector2 pos = rectTransform.anchoredPosition;
        pos.y = down;
        rectTransform.anchoredPosition = pos;
    }

}
