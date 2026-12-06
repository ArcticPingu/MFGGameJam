using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Candle : MonoBehaviour
{
    float time;
    Color target;

    public Light2D light;
    public Gradient gradient;

    public Material fire;

    void Update()
    {
        time -= Time.deltaTime;

        light.color = Color.Lerp(light.color, target, Time.deltaTime * 10);
        fire.SetColor("Color_1256EBB7", light.color);
        if(time < 0)
        {
            time = Random.Range(0.05f,0.3f);
            target = gradient.Evaluate(Random.Range(0f,1f)); 
        }
    }
}
