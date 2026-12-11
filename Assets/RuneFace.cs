using System.Linq;
using UnityEngine;

[System.Serializable]
public class RuneFace : DiceFace
{
    public int number;
    public override double OnCollision(Dice dice) 
    { 
        return 0;
    }

    public override double Value()
    {
        return number * GameManager.Instance.dices.Count(x => x.currentFace.IsOfType("rune"));
    }
}