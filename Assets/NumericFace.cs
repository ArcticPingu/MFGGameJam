[System.Serializable]
public class NumericFace : DiceFace
{
    public int number;
    public bool collisionEvent;

    public override double OnCollision(Dice dice) 
    { 
        if(!collisionEvent)
            return 0;

        return number; 
    }

    public override double Value()
    {
        return number;
    }
}