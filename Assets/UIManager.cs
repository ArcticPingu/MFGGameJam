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
        var state = GameManager.Instance.state;

        if(state != GameManager.GameState.planing && state != GameManager.GameState.upgrade)
            return;

        bool showUpgrade = dice.upgraded || state == GameManager.GameState.upgrade;
        infoPanel.ShowInfo(dice.upgraded ? "<color=green>" +  dice.diceType.diceName + "</color>" : dice.diceType.diceName, dice.diceType.description + (showUpgrade ? "\n <color=green>" + dice.diceType.upgradedDescription : ""), dice.gameObject.GetEntityId());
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
