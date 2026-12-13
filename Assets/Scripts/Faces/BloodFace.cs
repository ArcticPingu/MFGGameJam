using System.Linq;
using Unity.Collections;
using UnityEngine;

[System.Serializable]
public class BloodFace : DiceFace
{
    public int number;
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        if(dice.currentFace.IsOfType("animal"))
        {
            dice.DestroyDice();
            GameManager.Instance.bloodMult *= 6;
        }

        return 0;
    }

    public override double Value(Dice dice)
    {
        if(dice.upgraded)
        {
            int animals = GameManager.Instance.GetDiceInStash().Count(x => x.currentFace.IsOfType("animal"));
            return number * GameManager.Instance.bloodMult * (animals + 1);
        }

        return number * GameManager.Instance.bloodMult;
    }
}