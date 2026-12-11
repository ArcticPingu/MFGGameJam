using System;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public StartSymbol startSymbol;
    public InfoPanel infoPanel;
    public NewDicePanel[] rewards;

    public Image blocker;
    
    public void ShowStartSymbol(bool value)
    {
        startSymbol.showing = value;
    }

    public void ShowInfo(Dice dice)
    {
        if(GameManager.Instance.state == GameManager.GameState.planing)
            infoPanel.ShowInfo(dice.diceType.diceName, dice.diceType.description + (dice.upgraded ? "\n\n\n" + dice.diceType.upgradedDescription : ""), dice.gameObject.GetEntityId());
    }

    public void ShowReward()
    {
        foreach (var item in rewards)
        {
            item.PopulateRandomDice();
            item.SetActive(true);
        }
    }

    internal void HideReward()
    {
        foreach (var item in rewards)
        {
            item.SetActive(false);
        }
    }
}
