using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<Dice> dices;
    
    [ContextMenu("Play Round")]
    public void PlayRound()
    {
        foreach (Dice item in dices)
        {
            item.Roll();
        }
    }
}
