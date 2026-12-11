[System.Serializable]
public class BigDiceFace : DiceFace
{
    public int number;
    
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        return 0;
    }

    public override double Value(Dice dice)
    {
        return number;
    }

    public override void OnRollStart(Dice dice)
    {
        if(!dice.upgraded)
            return;

        foreach (var item in GameManager.Instance.GetDiceInPlay())
        {
            item.AddOutputFunction(x => x * 2);
        }
    }
}