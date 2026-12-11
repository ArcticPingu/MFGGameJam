using System.Collections.Generic;

[System.Serializable]
public class BunnyFace : DiceFace
{
    List<Dice> resolceAddedDice = new();
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        dice.AddOutputFunction(v => v * 1.3f);

        if(!resolceAddedDice.Contains(dice) && ownDice.upgraded)
            dice.addResolve += 1;

        resolceAddedDice.Add(dice);

        return 0;
    }

    public override double Value(Dice dice)
    {
        return 0;
    }

    public override void OnRollStart(Dice dice)
    {
        resolceAddedDice.Clear();
    }

}