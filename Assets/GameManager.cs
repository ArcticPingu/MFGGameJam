using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Collections;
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
    public GameObject soulsRemove;

    public GamePlaySong clip;    
    public enum GameState
    {
        intro,
        planing,
        rolling,
        reward,
        upgrade
    }

    public GameState state;
    bool soulsTextAnimation;
    int round;
    public GameObject[] startDice;
    public BossManager bossManager;
    public Collider2D totalBounds;
    public int maxDiceAmount = 5;

    [Header("Dice")]
    public double bloodMult = 1;
    

    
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
        bool first = true;

        foreach (var item in startDice)
        {
            if(first)
            {
                AddNewDice(item, RollArea.transform.position);
                first = false;
            }
            else
            {
                AddNewDice(item); 
            }
        }

        shaderMat.SetFloat("_Strength", 0);

        InvokeRepeating(nameof(DiceSafety), 1, 1);
    }

    int doneRolls;
    List<Dice> rolledDice;


    IEnumerator WaitForRolls(int totalRolls)
    {
        yield return new WaitUntil(() => doneRolls >= totalRolls);

        Debug.Log("Resolve");

        rolledDice.RemoveAll(x => x == null);
        
        foreach (Dice item in rolledDice)
            item.BeforeResolve();

        foreach (Dice item in rolledDice)
        {
            SpawnSoulsAdd(item.transform.position, item.Resolve());
        }

        yield return new WaitForSeconds(3);

        if(round >= 2)
            ChangeState(GameState.reward);
        else
            ChangeState(GameState.planing);
    }

    public void RequestExtra(double souls, Vector2 pos)
    {
        SpawnSoulsAdd(pos, souls);
    }

    void Roll()
    {
        if(state != GameState.planing)
            return;

        ChangeState(GameState.rolling);
        PlayRound();
    }

    public static double lastScore = 0;

    void Update()
    {
        lastScore = souls;
        
        if(state == GameState.planing)
        {
            foreach (var item in dices)
            {
                SelectMaxDice(item);
            }

            ui.ShowStartSymbol(selectedDice() == maxDiceAmount || selectedDice() >= dices.Count);
        }
        else if (state == GameState.rolling)
        {
            ui.ShowStartSymbol(false);
        }

        souls = Math.Round(souls);

        divider.gameObject.SetActive(state == GameState.rolling);

        if(!soulsTextAnimation)
            soulsText.text = souls.ToString();
    }
    
    void ChangeState(GameState newState, [CallerMemberName] string caller = "")
    {
        Debug.Log("ChangeState to: " + newState + "from: " + caller); 

        switch (newState)
        {
            case GameState.planing: 
                    round++;
                    StartCoroutine(ShowRoundNumber());

                    foreach (var item in dices)
                    {
                        if(item.disabled)
                        {
                            item.renderer.color = new Color(1,1,1);
                            item.rb.constraints = RigidbodyConstraints2D.None;
                            item.disabled = false;
                        }
                    }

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
                    ui.blocker.color = new Color(0,0,0,0);
                    StartCoroutine(LoadRetry());
                }
                break;
            case GameState.upgrade:
                state = GameState.upgrade;
            break;

            default:
                break;
        }
    }

    public Material shaderMat;
    public GamePlaySong endSong;


    IEnumerator LoadRetry()
    {
        AudioManager.Instance.SetSong(endSong);

        float strength = 0;

        while(strength < 1000)
        {
            shaderMat.SetFloat("_Strength", strength);
            strength += Time.deltaTime * 300;

            yield return null;
        }

        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("Retry");
    }

    IEnumerator ShowRoundNumber()
    {
        soulsTextAnimation = true;

        soulsText.text = "";

        int roundsLeft = 15 - (round + 3 * bossManager.bossRounds);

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

    public List<Dice> GetDiceInStash()
    {
        return dices.FindAll(x => StashArea.OverlapPoint(x.transform.position));
    }

    public List<Dice> GetDiceInPlay()
    {
        return dices.FindAll(x => RollArea.OverlapPoint(x.transform.position));
    }

    int selectedDice()
    {
        return dices.Count(x => x.selected == true); 
    }
    void SelectMaxDice(Dice dice)
    {
        if(RollArea.OverlapPoint(dice.rb.transform.position))
        {
            if(selectedDice() < maxDiceAmount && !dice.selected)
            {
                dice.selected = true;
            }
            else if(selectedDice() >= maxDiceAmount && !dice.selected && dice.dragTimeout < 0.2f)
            {
                dice.rb.linearVelocity = (StashArea.transform.position - dice.transform.position) * 5;
            }
        }
        else
        {
            if(dice.selected)
            {
                dice.selected = false;
            }
        }
    }

    void SpawnSoulsAdd(Vector2 pos, double val)
    {
        GameObject go = Instantiate(soulsAdd, pos + new Vector2(0,0.7f), Quaternion.identity);
        go.GetComponent<FloatingSouls>().Init(val);
    }

    public void AddNewDice(GameObject dice, Vector2? overridePos = null)
    {
        StartCoroutine(WaitForPlanningStart(dice, overridePos));
    }

    IEnumerator WaitForPlanningStart(GameObject dice, Vector2? overridePos = null)
    {
        yield return new WaitUntil(() => state == GameState.planing);

        Vector2 pos = (overridePos == null) ? StashArea.transform.position : overridePos.Value;
            Instantiate(dice, pos, Quaternion.identity);

        dice.GetComponent<Dice>().selected = false;
    }

    public void IntroDone()
    {
        bossManager.StartFirstBoss();
        ChangeState(GameState.planing);

        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSong(clip);
            AudioManager.Instance.SetGood(true);
            AudioManager.Instance.FadeOutMusic();
            AudioManager.Instance.FadeInMusic(5);
        }
    }

    public void RewardSelected()
    {
        round = 0;
        ChangeState(GameState.planing);
    }

    public void TakeSouls(Vector2 pos, double val)
    {
        souls -= val;

        GameObject go = Instantiate(soulsRemove, new Vector2(pos.x,3.84f), Quaternion.identity);
        go.GetComponent<FloatingSouls>().Init(val, pos.y);
    }

    public void UpgratedDice()
    {
        state = GameState.planing;
    }

    public void UpgrateDice()
    {
        ChangeState(GameState.upgrade);
    }


    void DiceSafety()
    {
        Bounds b = totalBounds.bounds;

        foreach (var item in dices)
        {
            Vector3 p = item.transform.position;
            float x = Mathf.Clamp(p.x, b.min.x + 0.2f, b.max.x - 0.2f);
            float y = Mathf.Clamp(p.y, b.min.y + 0.2f, b.max.y - 0.2f);
            if (x != p.x || y != p.y)
                item.transform.position = new Vector3(x, y, p.z);
        }
    }
}
