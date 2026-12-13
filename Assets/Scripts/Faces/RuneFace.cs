using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class RuneFace : DiceFace
{
    public int number;
    public Sprite colorSprite;
    public Color[] color;

    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        return 0;
    }

    public override double Value(Dice dice)
    {
        List<Dice> runeDice = GameManager.Instance.GetDiceInPlay().Where(x => x.currentFace.IsOfType("rune")).ToList();
        double nonRuneDice = GameManager.Instance.GetDiceInPlay().Count(x => !x.currentFace.IsOfType("rune"));

        double runeDiceAmount = runeDice.Count();
        double sameColorDice = GameManager.Instance.GetDiceInPlay().Count(x => x.currentFace.IsOfType("rune") && x.curentColor == dice.curentColor);
        
        if(sameColorDice > 1)
        {
            foreach (var item in GameManager.Instance.dices.Where(x => x.currentFace.IsOfType("rune") && x.curentColor == dice.curentColor))
            {
                item.ShowColorEventCMD();
            }
        }

        return Math.Pow(number * runeDiceAmount, sameColorDice) / Math.Max(1, nonRuneDice);
    }

    public override void OnRollStart(Dice dice)
    {
        dice.overlayRenderer.sprite = colorSprite;

        if(dice.upgraded) GameManager.Instance.GetDiceInPlay().ForEach(x => x.AddOutputFunction(x => x * GameManager.Instance.dices.Count(x => x.currentFace.IsOfType("rune"))));
    }

    public override void OnShowFace(Dice dice)
    {
        dice.overlayRenderer.sprite = colorSprite;
        dice.curentColor = color[UnityEngine.Random.Range(0,color.Length)];
        dice.overlayRenderer.color = dice.curentColor;
    }
}