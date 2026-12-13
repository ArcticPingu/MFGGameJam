using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dice : MonoBehaviour
{
    public float speed;
    public float rollLength;
    public float rerollTimeScale = 0.4f;

    public float dragTimeout = 0;
    public float hoverTimeout = 0;

    public bool selected;

    [SerializeField] public SpriteRenderer renderer;
    [SerializeField] public SpriteRenderer overlayRenderer;

    public Rigidbody2D rb;

    public DiceType diceType;

    protected bool rolling;
    AudioClip hover;
    [SerializeField] public bool disabled;
    System.Action rollCallbackSave;
    bool saveUsed;

    public Color glowColor;
    public int priority;
    public float glowTimeOut;


    public bool upgraded;
    public int addResolve = 0;

    public double wouldBeResolve;
    [System.NonSerialized] public double gambleSoulsTook;
    [System.NonSerialized] public int effectRepeats = 1;
    [System.NonSerialized] public int rerolls;
    [System.NonSerialized] public Color curentColor;
    [System.NonSerialized] public List<Dice> bunnyBoosted = new();
    [System.NonSerialized] public List<Dice> stolenDice = new();

    public AudioClip[] rollSoundEffect;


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
        currentFace.ResolveEvent(this);

        double value = currentFace.Value(this);

        foreach (var item in outputFunctions)
        {
            for (int i = 0; i < currentFace.affectedTimesMultiplyer * effectRepeats; i++)
            {
                value = item.Invoke(value); 
            }
        }

        if(addResolve > 0)
        {
            addResolve--;
            GameManager.Instance.RequestExtra(value, transform.position);

            Resolve();
        }

        outputFunctions.Clear();
        

        if(disabled)
        {
            renderer.color = new Color(1,1,1);
            rb.constraints = RigidbodyConstraints2D.None;
            disabled = false;

            wouldBeResolve = value;
            return 0;
        }
        
        return System.Math.Round(value);
    }

    [SerializeReference, SubclassSelector] public DiceFace currentFace;

    protected virtual IEnumerator RollAnimation(System.Action rollCallback)
    {
        rolling = true;

        if (diceType == null || diceType.faces.Count == 0)
        {
            Debug.LogError($"{name}: DiceType has no faces", this);
            rolling = false;
            yield break;
        }

        const int maxRerolls = 50;
        rerolls = 0;

        do
        {
            int throwRollLength = Mathf.Max(1, (int)(rollLength * Random.Range(0.7f, 1.3f)));

            int faceCount = diceType.faces.Count;
            int targetFace = PickWeightedFace();
            int startOffset = ((targetFace - (throwRollLength - 1)) % faceCount + faceCount) % faceCount;

            for (int i = 0; i < throwRollLength; i++)
            {
                currentFace = diceType.faces[(startOffset + i) % faceCount];
                currentFace.OnShowFace(this);

                renderer.sprite = currentFace.sprite;

                float speedFactor = 1/speed;
                float slowDownFactor = Mathf.Pow((float)i/throwRollLength, rollLength / 5);

                rb.linearVelocity = new Vector2(Random.Range(-2f, 2f), Random.Range(-2f, 2f));

                if(!disabled)
                    rb.angularVelocity = Random.Range(-60f, 60f);

                if(rollSoundEffect.Length > 0 && AudioManager.Instance != null && !disabled)
                {
                    AudioManager.Instance.PlayControlledOneshot(rollSoundEffect[Random.Range(0,rollSoundEffect.Length)], Random.Range(0.6f,1f), 0.1f);
                }

                float rerollFactor = rerolls > 0 ? rerollTimeScale : 1f;

                yield return new WaitForSeconds((speedFactor + slowDownFactor) * rerollFactor); //  * Random.Range(0.7f, 1.3f)
            }
        }
        while (currentFace.OnLanded(this) && ++rerolls < maxRerolls);

        if(!saveUsed)
            rollCallback.Invoke();

        rolling = false;
    }

    int PickWeightedFace()
    {
        float total = 0;
        foreach (var face in diceType.faces)
            total += Mathf.Max(0, face.weight);

        if (total <= 0)
            return Random.Range(0, diceType.faces.Count);

        float pick = Random.Range(0, total);
        for (int i = 0; i < diceType.faces.Count; i++)
        {
            pick -= Mathf.Max(0, diceType.faces[i].weight);
            if (pick < 0)
                return i;
        }

        return diceType.faces.Count - 1;
    }

    public void BeforeResolve()
    {
        currentFace.BeforeResolveEvent(this);
    }

    public void OnDrag()
    {
        if(GameManager.Instance.state == GameManager.GameState.upgrade)
        {
            if(upgraded)
                return;
                
            GameManager.Instance.UpgratedDice();
            upgraded = true;
            GetComponent<SpriteLocaShine>().shiny = true;
        }

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector3 newPos = new Vector3(mousePos.x, mousePos.y, 0);

        GetComponent<Rigidbody2D>().linearVelocity = (newPos - transform.position) * 10f;

        dragTimeout = 0.3f;

        
    }

    public void OnHover(bool upgrade)
    {
        if(hoverTimeout < 0.01f && AudioManager.Instance != null)
            AudioManager.Instance.PlayOneShot(hover);

        hoverTimeout = 0.1f;
        
        if(upgrade && !upgraded)
            ShowGlow(Color.green, 101);
        else
            ShowGlow(Color.red, 100);
    }

    void Update()
    {
        dragTimeout -= Time.deltaTime;
        dragTimeout = Mathf.Clamp01(dragTimeout);

        hoverTimeout -= Time.deltaTime;
        hoverTimeout = Mathf.Clamp01(hoverTimeout);

        GetComponent<Rigidbody2D>().linearDamping = 15 - (dragTimeout * 15 / 0.3f);
        
        if(selected)
        {
            ShowGlow(Color.turquoise, 0);
        }

        transform.GetChild(0).GetComponent<SpriteRenderer>().color = glowColor;
        transform.GetChild(0).gameObject.SetActive(glowTimeOut > 0.01f);

        if(glowTimeOut < 0)
            priority = -1;

        glowTimeOut -= Time.deltaTime;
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
        
        currentFace.OnCollision(collision.collider.GetComponent<Dice>(), this);
    }

    public void DisableTillRoundEnd()
    {
        if(!(GameManager.Instance.state == GameManager.GameState.rolling))
            return;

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


    public void ShowGlow(Color color, int priority)
    {
        if(this.priority > priority)
            return;

        this.glowTimeOut = 0.1f;
        this.priority = priority;
        this.glowColor = color;
    }

    Coroutine colorCor;
    Material overlayMat;
    public void ShowColorEventCMD()
    {
        if (colorCor != null) StopCoroutine(colorCor);
        colorCor = StartCoroutine(ShowColorEvent());
    }

    IEnumerator ShowColorEvent()
    {
        float time = 0;
        Color color = overlayRenderer.color;

        while(time < 15)
        {
            overlayMat.SetColor("Color_1256EBB7", Color.white * ((15 - time) + 1));
            time += Time.deltaTime * 5;

            yield return null;
        }

        overlayMat.SetColor("Color_1256EBB7", Color.white * 4);

    }

    void Awake()
    {
        if(overlayRenderer != null)
            overlayMat = overlayRenderer.material;
    }
}

[System.Serializable]
public abstract class DiceFace
{
    public Sprite sprite;
    public abstract double Value(Dice dice);
    public abstract double OnCollision(Dice collisionDice, Dice ownDice);
    public virtual void ResolveEvent(Dice dice) {}
    public virtual void OnRollStart(Dice dice) {}
    public virtual void OnShowFace(Dice dice) {}
    public virtual void BeforeResolveEvent(Dice dice) {}
    public virtual bool OnLanded(Dice dice) => false;

    
    public List<string> tags;

    public int affectedTimesMultiplyer = 1;
    public float weight = 1;

    public bool IsOfType(string tag)
    {
        return tags.Contains(tag);
    }
}