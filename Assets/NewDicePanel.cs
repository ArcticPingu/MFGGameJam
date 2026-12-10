using TMPro;
using UnityEngine;

public class NewDicePanel : MonoBehaviour
{
    public TextMeshProUGUI title;
    public TextMeshProUGUI info;
    public GameObject dice;

    public void PopulateRandomDice()
    {
        GameObject[] dice = Resources.LoadAll<GameObject>("DicePrefabs");
        this.dice = dice[Random.Range(0,dice.Length)];

        Dice diceComponent = this.dice.GetComponent<Dice>();

        UpdateInfo(diceComponent.diceType.diceName, diceComponent.diceType.description);
    }

    private void UpdateInfo(string title, string info)
    {
        this.title.text = title;
        this.info.text = info;
    }

    public void Select()
    {
        GameManager.Instance.AddNewDice(dice);
    }
}
