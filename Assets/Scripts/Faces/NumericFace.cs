[System.Serializable]
public class NumericFace : DiceFace
{
    public int number;
    public bool collisionEvent;
    
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        if(!collisionEvent)
            return 0;

        return number; 
    }

    public override double Value(Dice dice)
    {
        if(dice.upgraded)
            dice.addResolve *= 3;
            
        return number;
    }

    public override void ResolveEvent(Dice dice)
    {
        if(dice.upgraded)
            dice.effectRepeats = 3;
    }
}