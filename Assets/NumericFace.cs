[System.Serializable]
public class NumericFace : DiceFace
{
    public int number;

    public override int Value()
    {
        return number;
    }
}