using System;
using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    void Awake()
    {
        if(Instance!=null)
        {
            Destroy(Instance.gameObject);
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public AudioSource goodSource;
    public AudioSource badSource;
    public float goodTarget;
    public float badTarget;

    public AudioSource sfxSource;

    public GamePlaySong currentSong;
    public bool good;
    public void FadeInSong(GamePlaySong song, float delay = 0)
    {
        currentSong = song;

        if(delay > 0)
        {
            StartCoroutine(Delay(delay));
        }
        else
        {
            goodTarget = good ? 1 : 0;
            badTarget = good ? 0 : 1;
        }
    }
    IEnumerator Delay(float delay)
    {
        yield return new WaitForSeconds(delay);

        goodTarget = good ? 1 : 0;
        badTarget = good ? 0 : 1;
    }
    public void SetGood(bool isGood)
    {
        good = isGood;
        goodTarget = good ? 1 : 0;
        badTarget  = good ? 0 : 1;
    }
    public void FadeOutMusic()
    {
        goodTarget = 0;
        badTarget = 0;
    }

    public void PlayOneShot(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    void Update()
    {
        if(currentSong.goodPart != goodSource.clip || currentSong.badPart != badSource.clip)
        {
            goodTarget = 0;
            badTarget = 0;

            if(goodSource.volume < 0.01f && badSource.volume < 0.01f)
            {
                goodSource.clip = currentSong.goodPart;
                badSource.clip = currentSong.badPart;

                double startTime = AudioSettings.dspTime + 0.1;
                goodSource.PlayScheduled(startTime);
                badSource.PlayScheduled(startTime);

                SetGood(good);
            }
        }


        if(Mathf.Abs(goodSource.volume - goodTarget) > 0.01f)
        {
            goodSource.volume = Mathf.MoveTowards(goodSource.volume, goodTarget, Time.deltaTime);
        }

        if(Mathf.Abs(badSource.volume - badTarget) > 0.01f)
        {
            badSource.volume = Mathf.MoveTowards(badSource.volume, badTarget, Time.deltaTime);
        }

        if (goodSource.isPlaying && badSource.isPlaying && goodSource.clip != null && badSource.clip != null
            && goodSource.clip.frequency > 0 && badSource.clip.frequency > 0)
        {
            long target = (long)goodSource.timeSamples * badSource.clip.frequency / goodSource.clip.frequency;

            if (target >= 0 && target < badSource.clip.samples && Mathf.Abs((int)target - badSource.timeSamples) > 1024)
            {
                badSource.timeSamples = (int)target;
            }
        }
    }


}

[Serializable]
public struct GamePlaySong
{
    public AudioClip goodPart;
    public AudioClip badPart;
}
