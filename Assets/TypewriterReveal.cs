using TMPro;
using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(TMP_Text))]
public class TypewriterReveal : MonoBehaviour
{
    [Range(0, 1)] public float progress = 1;

    void LateUpdate()
    {
        var text = GetComponent<TMP_Text>();
        text.maxVisibleCharacters = Mathf.RoundToInt(progress * text.textInfo.characterCount);
    }
}