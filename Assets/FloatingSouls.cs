using TMPro;
using UnityEngine;

public class FloatingSouls : MonoBehaviour
{
    public TextMeshPro soulsText;

    public void Init(double number)
    {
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
        float targetY = Mathf.Lerp(startPos, 3.84f, t * t * t * t);

        // float targetY = Mathf.MoveTowards(startPos, 3.84f, time * Mathf.Abs(startPos - 3.84f));

        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, targetY);

        if(time >= 1)
        {
            
            GameManager.Instance.souls += value;

            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
