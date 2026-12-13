using System;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class GambleDiceFace : DiceFace
{
    public bool win;
    public override double OnCollision(Dice dice, Dice ownDice)
    {
        return 0;
    }

    public override double Value(Dice dice)
    {
        // OnRollStart runs on the face shown before the roll, Value on the face it lands on,
        // so the amount has to live on the die.
        return win ? dice.gambleSoulsTook * 2 : dice.upgraded ? dice.gambleSoulsTook : 0;
    }

    public override void OnRollStart(Dice dice)
    {
        dice.gambleSoulsTook = Math.Round(RandomGaussian() * GameManager.Instance.souls);

        Debug.Log("gamble: " + dice.gambleSoulsTook);

        GameManager.Instance.TakeSouls(dice.transform.position, dice.gambleSoulsTook);
    }

    public float RandomGaussian()
    {
        float u, v, S;

        do
        {
            u = 2.0f * UnityEngine.Random.value - 1.0f;
            v = 2.0f * UnityEngine.Random.value - 1.0f;
            S = u * u + v * v;
        }
        while (S >= 1.0f);

        float std = u * Mathf.Sqrt(-2.0f * Mathf.Log(S) / S);

        float mean = 0.3f;
        float sigma = (1 - mean) / 3.0f;
        return Mathf.Clamp(std * sigma + mean, 0.1f, 1);
    }
}