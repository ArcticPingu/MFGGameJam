[System.Serializable]
public class BunnyFace : DiceFace
{
    public override double OnCollision(Dice dice) 
    { 
        dice.AddOutputFunction(v => v * 2);

        return 0;
    }

    public override double Value()
    {
        return 0;
    }
}