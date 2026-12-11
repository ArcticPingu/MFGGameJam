using TMPro;
using UnityEngine;

public class FloatingSouls : MonoBehaviour
{
    public TextMeshPro soulsText;
    public bool remove;
    public float yTarget;

    public void Init(double number, float yTarget = 3.84f)
    {
        this.yTarget = yTarget;
        soulsText.text = number.ToString();
        rect = GetComponent<RectTransform>();
        startPos = rect.anchoredPosition.y;
        speed = Random.Range(0.7f,1.1f);
        value = number;
    }
    
    float time;
    RectTransform rect;
    float startPos;

    double value;
    float speed;

    void Update()
    {
        time += Time.deltaTime * speed;

        float t = Mathf.Clamp01(time);
        float targetY = Mathf.Lerp(startPos, yTarget, t * t * t * t);

        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, targetY);

        if(time >= 1)
        {
            if(!remove)
                GameManager.Instance.souls += value;

            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
