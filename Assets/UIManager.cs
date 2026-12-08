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
        if(GameManager.Instance.state == GameManager.GameState.planing)
            infoPanel.ShowInfo(dice.diceType.diceName, dice.diceType.description, dice.gameObject.GetEntityId());
    }
}
