using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    void Awake()
    {
        if(Instance!=null)
        {
            Destroy(Instance.gameObject);
        }
        Instance = this;

        ui.startSymbol.onClick.AddListener(Roll);
    }

    public double souls;
    public UIManager ui;

    [Header("Areas")]
    public Collider2D StashArea;
    public Collider2D RollArea;
    public List<Dice> dices;
    [SerializeField] TextMeshPro soulsText;

    public GameObject soulsAdd;
    
    public enum GameState
    {
        planing,
        rolling
    }

    public GameState state;

    
    [ContextMenu("Play Round")]
    public void PlayRound()
    {
        doneRolls = 0;
        rolledDice = new();
        int rolls = 0;

        foreach (Dice item in dices)
        {
            if(!item.selected)
                continue;

            rolls++;
            rolledDice.Add(item);
            item.Roll(() => doneRolls++);
        }

        StartCoroutine(WaitForRolls(rolls));
    }

    int doneRolls;
    List<Dice> rolledDice;


    IEnumerator WaitForRolls(int totalRolls)
    {
        yield return new WaitUntil(() => doneRolls >= totalRolls);

        Debug.Log("Resolve");

        foreach (Dice item in rolledDice)
        {
            SpawnSoulsAdd(item.transform.position, item.Resolve());
        }
    }

    void Roll()
    {
        if(state != GameState.planing)
            return;

        state = GameState.rolling;
        PlayRound();
    }

    void Update()
    {
        if(state == GameState.planing)
        {
            foreach (var item in dices)
            {
                SelectMaxDice(item);
            }

            ui.ShowStartSymbol(selectedDice == 5);
        }
        else if (state == GameState.rolling)
        {
            ui.ShowStartSymbol(false);
        }

        soulsText.text = souls + "";
    }

    int selectedDice;
    void SelectMaxDice(Dice dice)
    {
        if(RollArea.OverlapPoint(dice.rb.transform.position))
        {
            if(selectedDice < 5 && !dice.selected)
            {
                dice.selected = true;
                selectedDice += 1;
            }
            else if(selectedDice >= 5 && !dice.selected && dice.dragTimeout < 0.2f)
            {
                dice.rb.linearVelocity = (StashArea.transform.position - dice.transform.position) * 5;
            }
        }
        else
        {
            if(dice.selected)
            {
                dice.selected = false;
                selectedDice -= 1;
            }
        }
    }

    void SpawnSoulsAdd(Vector2 pos, double val)
    {
        GameObject go = Instantiate(soulsAdd, pos + new Vector2(0,0.7f), Quaternion.identity);
        go.GetComponent<FloatingSouls>().Init(val);
    }
}
