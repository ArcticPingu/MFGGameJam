using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class KillerBunnyFace : DiceFace
{
    public List<Dice> stolenDice;
    public int number;
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        if(!dice.currentFace.IsOfType("blood"))
        {
            dice.DisableTillRoundEnd();
            
            if(ownDice.upgraded)
            {
                stolenDice.Add(dice);
            }
        }

        return 0;
    }

    public override void ResolveEvent(Dice dice)
    {
        if(Random.Range(0,3) == 0)
        {
            GameManager.Instance.AddNewDice(dice.gameObject, dice.transform.position);
        }
    }

    public override double Value(Dice dice)
    {
        return number + stolenDice.Sum(x => x.wouldBeResolve);
    }

    public override void OnRollStart(Dice dice)
    {
        stolenDice.Clear();
    }

}