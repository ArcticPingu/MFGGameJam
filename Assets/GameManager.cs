using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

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
    public Collider2D divider;
    public List<Dice> dices;
    [SerializeField] TextMeshPro soulsText;

    public GameObject soulsAdd;
    public GamePlaySong clip;    
    public enum GameState
    {
        intro,
        planing,
        rolling,
        reward
    }

    public GameState state;
    bool soulsTextAnimation;
    int round;
    public GameObject[] startDice;
    public PlayableDirector director;
    public BossManager bossManager;

    [Header("Dice")]
    public int bloodMult = 1;

    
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

    void Start()
    {
        foreach (var item in startDice)
        {
            AddNewDice(item);
        }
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

        yield return new WaitForSeconds(3);

        if(round >= 3)
            ChangeState(GameState.reward);
        else
            ChangeState(GameState.planing);
    }

    void Roll()
    {
        if(state != GameState.planing)
            return;

        ChangeState(GameState.rolling);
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

            ui.ShowStartSymbol(selectedDice == 5 || selectedDice >= dices.Count);
        }
        else if (state == GameState.rolling)
        {
            ui.ShowStartSymbol(false);
        }

        divider.gameObject.SetActive(state == GameState.rolling);

        if(!soulsTextAnimation)
            soulsText.text = souls.ToString();
    }
    
    void ChangeState(GameState newState)
    {
        Debug.Log("ChangeState to" + newState); 

        switch (newState)
        {
            case GameState.planing: 
                    round++;
                    StartCoroutine(ShowRoundNumber());
                    state = GameState.planing;
                break;

            case GameState.rolling: 
                    state = GameState.rolling;
                break;
            
            case GameState.reward:
                if(bossManager.IncrementRound())
                {
                    ui.ShowReward();
                }
                else
                {
                    ui.blocker.gameObject.SetActive(true);
                    StartCoroutine(LoadRetry());
                }
                break;

            default:
                break;
        }
    }

    IEnumerator LoadRetry()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("Retry");
    }

    IEnumerator ShowRoundNumber()
    {
        soulsTextAnimation = true;

        soulsText.text = "";

        int roundsLeft = 10 - (round + 3 * bossManager.bossRounds);

        string wholeText = "";

        if(roundsLeft == 1 ) wholeText = roundsLeft + " Round Left";
        else wholeText = roundsLeft + " Rounds Left";

        int i = 0;

        while(i < 20)
        {   
            if(i < wholeText.Length)
            {
                soulsText.text += wholeText[i];
                
            }

            i++;

            yield return new WaitForSeconds(0.09f);
        }

        yield return new WaitForSeconds(2);

        soulsTextAnimation = false;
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

    public void AddNewDice(GameObject dice)
    {
        Instantiate(dice, StashArea.transform.position, Quaternion.identity);
    }

    public void IntroDone()
    {
        director.Play();
        ChangeState(GameState.planing);

        if(AudioManager.Instance != null)
            AudioManager.Instance.FadeInSong(clip);
    }

    public void RewardSelected()
    {
        round = 0;
        ChangeState(GameState.planing);
    }
}
