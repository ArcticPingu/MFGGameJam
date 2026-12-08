using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DiceType", menuName = "Dice/DiceType", order = 1)]
public class DiceType : ScriptableObject
{
    public string diceName;
    public string description;

    [SerializeReference, SubclassSelector] public List<DiceFace> faces = new List<DiceFace>();
}
