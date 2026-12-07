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
    }

    public double souls;
    public UIManager ui;

    [Header("Areas")]
    public Collider2D StashArea;
    public Collider2D RollArea;

    public List<Dice> dices;
    public List<Dice> oponentDices;

    [SerializeField] TextMeshPro soulsText;
    
    public enum GameState
    {
        planing,
        rolling
    }

    public GameState state;

    
    [ContextMenu("Play Round")]
    public void PlayRound()
    {
        foreach (Dice item in dices)
        {
            item.Roll();
        }
    }

    public void Resolve(bool lie)
    {
        // state = GameState.resolution;
    }

    void Update()
    {
        if(state == GameState.planing)
        {
            foreach (var item in dices)
            {
                SelectMaxDice(item);
            }

            soulsText.text = souls + "";
            ui.ShowStartSymbol(selectedDice == 5);
        }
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
}
