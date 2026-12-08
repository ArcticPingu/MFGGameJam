[System.Serializable]
public class NumericFace : DiceFace
{
    public int number;
    public bool collisionEvent;

    public override int onCollision(Dice dice) 
    { 
        if(!collisionEvent)
            return 0;

        return number; 
    }

    public override int Value()
    {
        return number;
    }
}