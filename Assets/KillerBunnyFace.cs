using UnityEngine;

[System.Serializable]
public class KillerBunnyFace : DiceFace
{
    public int number;
    public override int onCollision(Dice dice) 
    { 
        dice.DisableTillRoundEnd();
        return 0;
    }

    public override void ResolveEvent(Dice dice)
    {
        if(Random.Range(0,3) == 0)
        {
            GameManager.Instance.AddNewDice(dice.gameObject);
        }
    }

    public override int Value()
    {
        return number;
    }
}