using System.Collections.Generic;

[System.Serializable]
public class BunnyFace : DiceFace
{
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        dice.AddOutputFunction(v => v * 1.5f);

        if(!ownDice.bunnyBoosted.Contains(dice) && ownDice.upgraded)
            dice.addResolve += 1;

        ownDice.bunnyBoosted.Add(dice);

        return 0;
    }

    public override double Value(Dice dice)
    {
        return 0;
    }

    public override void OnRollStart(Dice dice)
    {
        dice.bunnyBoosted.Clear();
    }

}