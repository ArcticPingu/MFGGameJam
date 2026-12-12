using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossManager : MonoBehaviour
{
    public int bossRounds;
    public int bossID;

    public TextMeshProUGUI bossName;
    public TextMeshProUGUI bossPhrase;
    public TextMeshProUGUI bossSouls;
    public AudioSource voice;
    public PlayableDirector director;

    [SerializeField] public List<Boss> bosses;
    public Candle candle;

    void UpdateBossInfo(int id)
    {
        
        bossID = id;
        
        bossName.text = bosses[id].bossName;
        bossSouls.text = bosses[id].bossSouls.ToString();
        bossPhrase.text = bosses[id].bossPhrase;

        voice.clip = bosses[id].intro;

        director.Play();

        voice.PlayDelayed(1);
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

        if(bossRounds < 5)
            return true;


        if(GameManager.Instance.souls >= bosses[bossID].bossSouls)
        {
            bossRounds = 0;
            UpdateBossInfo(bossID + 1);
            GameManager.Instance.maxDiceAmount += 1;
            return true;
        }
        else
        {
            return false;
        }
    }

    public void StartFirstBoss()
    {
        UpdateBossInfo(bossRounds);
    }
}

[System.Serializable]
public class Boss
{
    public string bossName;
    public double bossSouls;
    public string bossPhrase;
    public AudioClip intro;
    public AudioClip winOutro;

}