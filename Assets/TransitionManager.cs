using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance;
    public Canvas canvas;
    void Awake()
    {
        if(Instance!=null)
        {
            Destroy(Instance.gameObject);
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public Image curtain;
    public void SetCurtain(bool up, Action onComplete = null)
    {
        StopAllCoroutines();
        StartCoroutine(SetCurtainAnimation(up, onComplete));
    }

    void Update()
    {
        canvas.worldCamera = Camera.main;
    }
    IEnumerator SetCurtainAnimation(bool up, Action onComplete)
    {
        float target = up ? 610 : 0;
        float start = curtain.rectTransform.sizeDelta.y;
        float current;
        float time = 0.001f;

        while(time < 1)
        {
            current = Mathf.Lerp(start, target, Mathf.Pow(time, 0.5f));
            curtain.rectTransform.sizeDelta = new Vector2(879, current);
            time += Time.deltaTime * 0.4f;
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        if(onComplete != null)
            onComplete.Invoke();
    }
}
