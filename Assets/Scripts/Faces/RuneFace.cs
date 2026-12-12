using System.Linq;
using UnityEngine;

[System.Serializable]
public class RuneFace : DiceFace
{
    public int number;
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
        if(dice.upgraded) GameManager.Instance.GetDiceInPlay().ForEach(x => x.AddOutputFunction(x => x * GameManager.Instance.dices.Count(x => x.currentFace.IsOfType("rune"))));
    }

}