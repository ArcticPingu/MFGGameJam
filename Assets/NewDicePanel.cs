using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewDicePanel : MonoBehaviour
{
    public TextMeshProUGUI title;
    public TextMeshProUGUI info;
    public GameObject dice;
    public Image diceImage;

    public void PopulateRandomDice()
    {
        GameObject[] dice = Resources.LoadAll<GameObject>("DicePrefabs");
        this.dice = dice[Random.Range(0,dice.Length)];

        Dice diceComponent = this.dice.GetComponent<Dice>();

        UpdateInfo(diceComponent.diceType.diceName, diceComponent.diceType.description, diceComponent.diceType.faces[0].sprite);
    }

    private void UpdateInfo(string title, string info, Sprite sprite)
    {
        this.title.text = title;
        this.info.text = info;
        this.diceImage.sprite = sprite;
    }

    public void Select()
    {
        GameManager.Instance.AddNewDice(dice);
        GameManager.Instance.RewardSelected();
        GameManager.Instance.ui.HideReward();
    }

    public void SetActive(bool value)
    {
        gameObject.SetActive(value);
    }
}
