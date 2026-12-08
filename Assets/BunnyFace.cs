[System.Serializable]
public class BunnyFace : DiceFace
{
    public override int onCollision(Dice dice) 
    { 
        dice.AddOutputFunction(v => v * 2);

        return 0;
    }

    public override int Value()
    {
        return 0;
    }
}