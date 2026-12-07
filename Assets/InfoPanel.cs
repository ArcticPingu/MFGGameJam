using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    public float swayLeft = 265;
    public float swayRight = 300;
    public float down = 700;

    public bool showing;
    public RectTransform rectTransform;


    void Update()
    {
        float target = 0;

        if(showing)
        {
            bool up = (Time.time % 10) > 5;
            target = Mathf.SmoothStep(swayLeft, swayRight, up ? (5 - (Time.time % 5) )/ 5 : (Time.time % 5) / 5);
        }
        else
        {
            target = Mathf.SmoothStep(rectTransform.anchoredPosition.x, down, Time.time % 1);
        }

        Vector2 pos = rectTransform.anchoredPosition;

        pos.x = Mathf.Lerp(pos.x, target, Time.deltaTime * 4);

        rectTransform.anchoredPosition = pos;
    }

    void Start()
    {
        Vector2 pos = rectTransform.anchoredPosition;
        pos.x = down;
        rectTransform.anchoredPosition = pos;
    }
}
