using System.Linq;
using UnityEngine;

[System.Serializable]
public class DoubleOrHalfFace : DiceFace
{
    public bool win;
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        return 0;
    }

    public override double Value(Dice dice)
    {
        return dice.upgraded ? (Random.Range(0,11) == 0 ? GameManager.Instance.souls : 0) : 0;
    }

    public override void OnRollStart(Dice dice)
    {
        foreach (var item in GameManager.Instance.GetDiceInPlay())
        {
            item.AddOutputFunction(x => this.win ? x * 2 : x / 2);
        }
    }
}