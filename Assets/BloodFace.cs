using UnityEngine;

[System.Serializable]
public class BloodFace : DiceFace
{
    public int number;
    public override int onCollision(Dice dice) 
    { 
        if(dice.currentFace.IsOfType("animal"))
        {
            dice.gameObject.SetActive(false);
            Object.Destroy(dice.gameObject);

            GameManager.Instance.bloodMult *= 2;
        }

        return 0;
    }

    public override int Value()
    {
        return number * GameManager.Instance.bloodMult;
    }
}