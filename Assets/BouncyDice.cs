using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BouncyDice : Dice
{
    [Header("Bouncy Vars")]
    public PhysicsMaterial2D material2D;
    public bool rollFaces;

    void Awake()
    {
        GetComponent<Rigidbody2D>().sharedMaterial = material2D;
        GetComponent<Rigidbody2D>().mass = 5;
        GetComponent<Rigidbody2D>().angularDamping = 1000;
    }

    protected override IEnumerator RollAnimation(System.Action rollCallback)
    {
        rolling = true;

        if (diceType == null || diceType.faces.Count == 0)
        {
            Debug.LogError($"{name}: DiceType has no faces", this);
            rolling = false;
            yield break;
        }

        for (int i = 0; i < rollLength + Random.Range(-3, 6); i++)
        {
            currentFace = diceType.faces[i % diceType.faces.Count];
            
            renderer.sprite = currentFace.sprite;

            float speedFactor = 1/speed;

            Vector2 direction = new Vector2(Random.Range(-50f, 50f), Random.Range(-50f, 50f));
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            
            if(!disabled)
                rb.rotation = angle;

            rb.linearVelocity = direction;

            if(rollSoundEffect.Length > 0 && AudioManager.Instance != null && !disabled)
            {
                AudioManager.Instance.PlayControlledOneshot(rollSoundEffect[Random.Range(0,rollSoundEffect.Length)], Random.Range(0.6f,1f), 0.05f);
            }

            yield return new WaitForSeconds(speedFactor * Random.Range(0.7f, 1.3f)); //  
        }

        rollCallback.Invoke();

        rolling = false;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(!collision.collider.gameObject.CompareTag("dice") || GameManager.Instance.state != GameManager.GameState.rolling)
            return;
        
        Debug.Log("Dice Collision");


        currentFace.OnCollision(collision.collider.GetComponent<Dice>(), this);
    }
}
