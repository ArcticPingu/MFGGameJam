using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class Dice : MonoBehaviour
{
    public float speed;
    public float rollLength;

    public float dragTimeout = 0;
    public float hoverTimeout = 0;

    public bool selected;

    [SerializeField] SpriteRenderer renderer;
    public Rigidbody2D rb;

    public DiceType diceType;

    bool rolling;

    public void Roll(System.Action rollCallback)
    {
        StopAllCoroutines();
        StartCoroutine(RollAnimation(rollCallback));
    }

    // IEnumerator Shake()
    // {
    //     while(rolling)
    //     {

    //         yield return new WaitForSeconds(Random.Range(0.03f, 0.1f));
    //     }
    // }

    public int Resolve()
    {
        Debug.Log(currentFace.Value());
        return currentFace.Value();
    }

    [SerializeReference, SubclassSelector] public DiceFace currentFace;

    IEnumerator RollAnimation(System.Action rollCallback)
    {
        rolling = true;

        int throwRollLength = (int)(rollLength * Random.Range(0.7f, 1.3f));

        for (int i = 0; i < throwRollLength; i++)
        {
            currentFace = diceType.faces[i % diceType.faces.Count];
            
            renderer.sprite = currentFace.sprite;

            float speedFactor = 1/speed;
            float slowDownFactor = Mathf.Pow((float)i/throwRollLength, rollLength / 5);

            rb.linearVelocity = new Vector2(Random.Range(-2f, 2f), Random.Range(-2f, 2f));
            rb.angularVelocity = Random.Range(-60f, 60f);

            yield return new WaitForSeconds(speedFactor + slowDownFactor); //  * Random.Range(0.7f, 1.3f)
        }

        rollCallback.Invoke();

        rolling = false;
    }

    public void OnDrag()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector3 newPos = new Vector3(mousePos.x, mousePos.y, 0);

        GetComponent<Rigidbody2D>().linearVelocity = (newPos - transform.position) * 10f;

        dragTimeout = 0.3f;
    }

    public void OnHover()
    {
        hoverTimeout = 0.1f;
    }

    void Update()
    {
        dragTimeout -= Time.deltaTime;
        dragTimeout = Mathf.Clamp01(dragTimeout);

        hoverTimeout -= Time.deltaTime;
        hoverTimeout = Mathf.Clamp01(hoverTimeout);

        GetComponent<Rigidbody2D>().linearDamping = 15 - (dragTimeout * 15 / 0.3f);
        
        transform.GetChild(1).gameObject.SetActive(dragTimeout > 0.1f);
        transform.GetChild(0).gameObject.SetActive(selected);
        transform.GetChild(1).gameObject.SetActive(hoverTimeout > 0.01f);

    }

    void Start()
    {
        GameManager.Instance.dices.Add(this);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.dices.Remove(this);
    }
}

[System.Serializable]
public abstract class DiceFace
{
    public Sprite sprite;
    public abstract int Value();
}