using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dice : MonoBehaviour
{
    public float speed;
    public float rollLength;

    public float dragTimeout = 0;
    public float hoverTimeout = 0;

    public bool selected;

    [SerializeField] protected SpriteRenderer renderer;
    public Rigidbody2D rb;

    public DiceType diceType;

    protected bool rolling;
    AudioClip hover;
    [SerializeField] protected bool disabled;
    System.Action rollCallbackSave;
    bool saveUsed;
    public void Roll(System.Action rollCallback)
    {
        StopAllCoroutines();

        rollCallbackSave = rollCallback;

        currentFace.OnRollStart(this);

        StartCoroutine(RollAnimation(rollCallback));
    }

    // IEnumerator Shake()
    // {
    //     while(rolling)
    //     {

    //         yield return new WaitForSeconds(Random.Range(0.03f, 0.1f));
    //     }
    // }

    public double Resolve()
    {
        if(disabled)
        {
            renderer.color = new Color(1,1,1);
            rb.constraints = RigidbodyConstraints2D.None;
            return 0;
        }
        
        currentFace.ResolveEvent(this);

        double value = currentFace.Value();

        foreach (var item in outputFunctions)
        {
            value = item.Invoke(value);
        }

        outputFunctions.Clear();
        
        return value;
    }

    [SerializeReference, SubclassSelector] public DiceFace currentFace;

    protected virtual IEnumerator RollAnimation(System.Action rollCallback)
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

            if(!disabled)
                rb.angularVelocity = Random.Range(-60f, 60f);

            yield return new WaitForSeconds(speedFactor + slowDownFactor); //  * Random.Range(0.7f, 1.3f)
        }

        if(!saveUsed)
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
        if(hoverTimeout < 0.01f && AudioManager.Instance != null)
            AudioManager.Instance.PlayOneShot(hover);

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
        renderer.sprite = diceType.faces[0].sprite;
        currentFace = diceType.faces[0];

        hover = Resources.Load<AudioClip>("DiceHover");
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.dices.Remove(this);
    }

    List<System.Func<double, double>> outputFunctions = new();
    public void AddOutputFunction(System.Func<double, double> func)
    {
        outputFunctions.Add(func);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(!collision.collider.gameObject.CompareTag("dice") || GameManager.Instance.state != GameManager.GameState.rolling)
            return;
        
        currentFace.OnCollision(collision.collider.GetComponent<Dice>());
    }

    public void DisableTillRoundEnd()
    {
        disabled = true;
        renderer.color = new Color(1,1,1,0.3f);
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    public void DestroyDice()
    {
        if(rolling)
        {
            saveUsed = true;
            rollCallbackSave.Invoke();
        }

        gameObject.SetActive(false);
        Object.Destroy(gameObject);
    }
}

[System.Serializable]
public abstract class DiceFace
{
    public Sprite sprite;
    public abstract double Value();
    public abstract double OnCollision(Dice dice);
    public virtual void ResolveEvent(Dice dice) {}
    public virtual void OnRollStart(Dice dice) {}
    public List<string> tags;

    public bool IsOfType(string tag)
    {
        return tags.Contains(tag);
    }
}