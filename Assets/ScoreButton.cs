using TMPro;
using UnityEngine;

public class ScoreButton : MonoBehaviour
{
    public TextMeshProUGUI text;
    void Update()
    {
        text.text = "Souls: " + GameManager.lastScore;
    }
}
