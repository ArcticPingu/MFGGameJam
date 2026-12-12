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
        return number * GameManager.Instance.dices.Count(x => x.currentFace.IsOfType("rune"));
    }

    public override void OnRollStart(Dice dice)
    {
        dice.overlayRenderer.sprite = colorSprite;

        if(dice.upgraded) GameManager.Instance.GetDiceInPlay().ForEach(x => x.AddOutputFunction(x => x * GameManager.Instance.dices.Count(x => x.currentFace.IsOfType("rune"))));
    }

    public override void OnShowFace(Dice dice)
    {
        dice.overlayRenderer.sprite = colorSprite;
        dice.curentColor = color[Random.Range(0,color.Length)];
        dice.overlayRenderer.color = dice.curentColor;
    }


}