using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteLocaShine : MonoBehaviour
{
    static readonly int SpriteUVRectId = Shader.PropertyToID("_SpriteUVRect");
    static readonly int SpriteRightId = Shader.PropertyToID("_SpriteRight");

    SpriteRenderer spriteRenderer;
    MaterialPropertyBlock block;
    Sprite lastSprite;
    Vector4 uvRect = new Vector4(0, 0, 1, 1);
    public Material material;

    public bool shiny;

    void OnEnable()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        block ??= new MaterialPropertyBlock();
        lastSprite = null;

        material = spriteRenderer.material;
    }

    void LateUpdate()
    {
        if (spriteRenderer.sprite != lastSprite)
            UpdateUVRect();

        spriteRenderer.GetPropertyBlock(block);
        block.SetVector(SpriteUVRectId, uvRect);
        block.SetVector(SpriteRightId, transform.right);
        spriteRenderer.SetPropertyBlock(block);
    }

    void UpdateUVRect()
    {
        Sprite sprite = spriteRenderer.sprite;
        lastSprite = sprite;
        if (sprite == null)
            return;

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        foreach (Vector2 uv in sprite.uv)
        {
            min = Vector2.Min(min, uv);
            max = Vector2.Max(max, uv);
        }
        uvRect = new Vector4(min.x, min.y, max.x - min.x, max.y - min.y);
    }

    float time;

    void Update()
    {
        float clampedTime = Mathf.Clamp01(time);

        material.SetFloat("_ShineLocation", shiny ? clampedTime : 0);
        

        if(shiny)
        {
            time += Time.deltaTime / 2.3f;
            
            if(time > 1)
            {
                time = Random.Range(-1f, 0f);
            }
        }
    }
}
