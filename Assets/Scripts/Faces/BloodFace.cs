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
            GameManager.Instance.bloodMult *= 2;
        }

        return 0;
    }

    public override double Value(Dice dice)
    {
        if(dice.upgraded)
        {
            int animals = GameManager.Instance.GetDiceInStash().Select(x => x.currentFace.IsOfType("animal")).Count();
            return number * GameManager.Instance.bloodMult * animals;
        }

        return number * GameManager.Instance.bloodMult;
    }
}