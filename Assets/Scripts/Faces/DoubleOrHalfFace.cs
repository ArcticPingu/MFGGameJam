using System.Linq;
using UnityEngine;

[System.Serializable]
public class DoubleOrHalfFace : DiceFace
{
    public bool win;
    public override double OnCollision(Dice dice, Dice ownDice)
    {
        return 0;
    }

    public override double Value(Dice dice)
    {
        return 0;
    }

    public override bool OnLanded(Dice dice)
    {
        foreach (var item in GameManager.Instance.GetDiceInPlay())
        {
            if (win)
            {
                item.AddOutputFunction(x => x * 2);

                if (dice.upgraded)
                    item.addResolve += 1;
            }
            else if (dice.rerolls == 0)
            {
                item.AddOutputFunction(x => x / 2);
            }
        }

        return win;
    }

}
