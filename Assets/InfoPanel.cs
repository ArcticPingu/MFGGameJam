using System;
using TMPro;
using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    public float swayLeft = 265;
    public float swayRight = 300;
    public float down = 700;

    [SerializeField] private bool showing;
    public RectTransform rectTransform;

    public TextMeshProUGUI title;
    public TextMeshProUGUI info;

    void Update()
    {
        float target = 0;

        if(showing)
        {
            bool up = (Time.time % 10) > 5;
            target = Mathf.SmoothStep(swayLeft, swayRight, up ? (5 - (Time.time % 5) )/ 5 : (Time.time % 5) / 5);

            if(showTimer < 0 || cooldownTimer > 0)
                showing = false;
                
            showTimer -= Time.deltaTime;
        }
        else
        {
            if(cooldownTimer < 0 && showTimer > 0.1f)
                showing = true;
                
            cooldownTimer -= Time.deltaTime;

            target = down;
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

    EntityId currentId;
    public float showTimer;
    public float cooldownTimer;
    bool updated;

    public void ShowInfo(string title, string info, EntityId id)
    {
        if(currentId == id)
        {
            showTimer = 0.25f;

            if(!updated)
                UpdateInfo(title, info);
            else if(this.info.text != info || this.title.text != title)
            {
                this.title.text = title;
                this.info.text = info;
            }

            updated = true;
        }
        else
        {
            currentId = id;
            cooldownTimer = 0.15f;
            updated = false;
        }
    }

    private void UpdateInfo(string title, string info)
    {
        showTimer = 1.3f;

        this.title.text = title;
        this.info.text = info;
    }
}
