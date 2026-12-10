using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonEvents : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public AudioClip hover;
    public AudioClip click;
    
    public bool glowmat;
    public Material mat;
    public TextMeshProUGUI mesh;

    [ColorUsage(true,true)] public Color normalColor;
    [ColorUsage(true,true)] public Color highliteColor;

    void Start()
    {
        if(glowmat)
        {
            mat = mesh.fontMaterial;
        }

        if(click != null)
            GetComponent<Button>().onClick.AddListener(ClickSound);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlayOneShot(hover);

        if(glowmat)
            mat.SetColor("_FaceColor", highliteColor);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(glowmat)
            mat.SetColor("_FaceColor", normalColor);
    }

    public void ClickSound()
    {
        AudioManager.Instance.PlayOneShot(click);
    }
}
