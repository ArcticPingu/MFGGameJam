using UnityEngine;

public class UIManager : MonoBehaviour
{
    public StartSymbol startSymbol;
    public InfoPanel infoPanel;
    
    public void ShowStartSymbol(bool value)
    {
        startSymbol.showing = value;
    }

    public void ShowInfo(Dice dice)
    {
    }
}
