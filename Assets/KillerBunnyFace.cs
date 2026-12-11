using UnityEngine;

[System.Serializable]
public class KillerBunnyFace : DiceFace
{
    public int number;
    public override double OnCollision(Dice dice) 
    { 
        dice.DisableTillRoundEnd();
        return 0;
    }

    public override void ResolveEvent(Dice dice)
    {
        if(Random.Range(0,3) == 0)
        {
            GameManager.Instance.AddNewDice(dice.gameObject, dice.transform.position);
        }
    }

    public override double Value()
    {
        return number;
    }
}