using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice : MonoBehaviour
{
    public List<Sprite> sprites;
    public float speed;
    public float rollLength;

    [SerializeField] SpriteRenderer renderer;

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
            renderer.sprite = sprites[i % sprites.Count];

            float speedFactor = 1/speed;
            float slowDownFactor = Mathf.Pow((float)i/throwRollLength, rollLength / 5);

            Debug.Log(speedFactor + slowDownFactor);

            yield return new WaitForSeconds(speedFactor + slowDownFactor); //  * Random.Range(0.7f, 1.3f)
        }
        
    }
}
