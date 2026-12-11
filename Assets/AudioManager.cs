using System;
using System.Collections;
using System.Collections.Generic;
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
        Debug.Log("FadeIn");

        if(delay > 0)
        {
            StartCoroutine(Delay(delay, song));
        }
        else
        {
            currentSong = song;
            goodTarget = good ? 1 : 0;
            badTarget = good ? 0 : 1;
        }
    }
    IEnumerator Delay(float delay, GamePlaySong song)
    {
        yield return new WaitForSeconds(delay);

        Debug.Log("DelayFadeIn");

        currentSong = song;

        goodTarget = good ? 1 : 0;
        badTarget = good ? 0 : 1;
    }
    public void SetGood(bool isGood)
    {
        Debug.Log("SetGood");

        good = isGood;
        goodTarget = good ? 1 : 0;
        badTarget  = good ? 0 : 1;
    }
    public void FadeOutMusic()
    {
        Debug.Log("FadeOut");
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
    
    AudioSource[] pool = new AudioSource[80];
    int next;

    public void PlayControlledOneshot(AudioClip sound, float pitch, float volume)
    {
        AudioSource source = pool[next];
        next = (next + 1) % pool.Length;

        source.clip = sound;
        source.pitch = pitch;
        source.volume = volume;
        source.Play();
    }
    

    void Start()
    {
        CreatePool();
    }


    void CreatePool()
    {
        for (int i = 0; i < 80; i++)
        {
            GameObject soundObject = new GameObject("SFX_" + i);
            soundObject.transform.parent = transform;

            AudioSource audioSource = soundObject.AddComponent<AudioSource>();

            pool[i] = audioSource;
        }
    }

}

[Serializable]
public struct GamePlaySong
{
    public AudioClip goodPart;
    public AudioClip badPart;
}
