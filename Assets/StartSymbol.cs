using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartSymbol : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UnityEvent onClick;
    public bool showing;
    public RectTransform rectTransform;

    public float swayHigh = -150;
    public float swayLow = -200;
    public float down = -500;

    public Material showMat;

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

        
        showMat = transform.GetChild(0).GetComponent<Image>().material;
        SetColor(new Color(161, 191, 73) / 255);
    }

    void SetColor(Color color)
    {
        showMat.SetColor("Color_1256EBB7", color);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetColor(new Color(161, 191, 73) / 255);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Color color = 0.1f * new Color(161, 191, 73);
        color.a = 1;

        SetColor(color);

    }
}
