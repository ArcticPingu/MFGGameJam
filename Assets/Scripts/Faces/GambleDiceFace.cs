using System;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class GambleDiceFace : DiceFace
{
    public bool win;
    public double soulsTook;
    public override double OnCollision(Dice dice, Dice ownDice) 
    { 
        return 0;
    }

    public override double Value(Dice dice)
    {
        return win ? soulsTook * 2 : dice.upgraded ? soulsTook : 0;
    }

    public override void OnRollStart(Dice dice)
    {
        soulsTook = Math.Round(RandomGaussian() * GameManager.Instance.souls);

        Debug.Log("gamble: " + soulsTook);

        GameManager.Instance.TakeSouls(dice.transform.position, soulsTook);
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
        return Mathf.Clamp(std * sigma + mean, 0, 1);
    }
}