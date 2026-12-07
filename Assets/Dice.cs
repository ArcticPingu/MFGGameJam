using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dice : MonoBehaviour
{
    public float speed;
    public float rollLength;

    public float dragTimeout = 0;
    public bool selected;

    [SerializeField] SpriteRenderer renderer;
    public Rigidbody2D rb;

    public DiceType diceType;


    public void Roll()
    {
        // StopAllCoroutines();
        StartCoroutine(RollAnimation());
    }

    IEnumerator RollAnimation()
    {
        int throwRollLength = (int)(rollLength * Random.Range(0.7f, 1.3f));

        for (int i = 0; i < throwRollLength; i++)
        {
            renderer.sprite = diceType.faces[i % diceType.faces.Count].sprite;

            float speedFactor = 1/speed;
            float slowDownFactor = Mathf.Pow((float)i/throwRollLength, rollLength / 5);

            Debug.Log(speedFactor + slowDownFactor);

            yield return new WaitForSeconds(speedFactor + slowDownFactor); //  * Random.Range(0.7f, 1.3f)
        }
        
    }

    public void OnDrag()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector3 newPos = new Vector3(mousePos.x, mousePos.y, 0);

        GetComponent<Rigidbody2D>().linearVelocity = (newPos - transform.position) * 10f;

        dragTimeout = 0.3f;
    }

    void Update()
    {
        dragTimeout -= Time.deltaTime;
        dragTimeout = Mathf.Clamp01(dragTimeout);

        GetComponent<Rigidbody2D>().linearDamping = 15 - (dragTimeout * 15 / 0.3f);
        
        transform.GetChild(1).gameObject.SetActive(dragTimeout > 0.1f);
        transform.GetChild(0).gameObject.SetActive(selected);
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
public class DiceFace
{
    public Sprite sprite;
    public int value;
}