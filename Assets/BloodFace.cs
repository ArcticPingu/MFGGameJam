using UnityEngine;

[System.Serializable]
public class BloodFace : DiceFace
{
    public int number;
    public override double OnCollision(Dice dice) 
    { 
        if(dice.currentFace.IsOfType("animal"))
        {
            dice.DestroyDice();
            GameManager.Instance.bloodMult *= 2;
        }

        return 0;
    }

    public override double Value()
    {
        return number * GameManager.Instance.bloodMult;
    }
}