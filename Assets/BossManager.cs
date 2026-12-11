using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossManager : MonoBehaviour
{
    public int bossRounds;
    public int bossID;

    public TextMeshProUGUI bossName;
    public Image bossImage;
    public TextMeshProUGUI bossSouls;

    [SerializeField] public List<Boss> bosses;
    public Candle candle;

    void UpdateBossInfo(int id)
    {
        bossID = id;
        
        bossName.text = bosses[id].bossName;

        if(bosses[id].bossSprite != null)
            bossImage.sprite = bosses[id].bossSprite;

        bossSouls.text = bosses[id].bossSouls.ToString() + " Souls";
    }

    public bool IncrementRound()
    {
        bossRounds++;

        if(bossRounds == 4 && GameManager.Instance.souls < bosses[bossID].bossSouls)
        {
            if(AudioManager.Instance != null)
                AudioManager.Instance.SetGood(false);

            candle.bad = true;
        }
        else
        {
            candle.bad = false;
        }

        if(bossRounds < 4)
            return true;


        if(GameManager.Instance.souls >= bosses[bossID].bossSouls)
        {
            UpdateBossInfo(bossRounds);
            return true;
        }
        else
        {
            return false;
        }
    }

    void Start()
    {
        UpdateBossInfo(bossRounds);
    }
}

[System.Serializable]
public class Boss
{
    public string bossName;
    public double bossSouls;

    public Sprite bossSprite;
}