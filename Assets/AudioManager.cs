using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public GamePlaySong currentSong;
    public bool good;
    public float volumeTarget;

    public void SetSong(GamePlaySong song)
    {
        currentSong = song;
    }
    IEnumerator Delay(float delay, float volTarget)
    {
        yield return new WaitForSeconds(delay);
        volumeTarget = volTarget;
    }

    public void SetGood(bool isGood)
    {
        Debug.Log("SetGood: " + isGood);
        good = isGood;
    }
    public void FadeOutMusic(float delay = 0)
    {
        if(delay > 0)
            StartCoroutine(Delay(delay, 0));

        Debug.Log("fadeOut");

        volumeTarget = 0;
    }

    public void FadeInMusic(float delay = 0)
    {
        if(delay > 0)
            StartCoroutine(Delay(delay, 1));

        Debug.Log("fadeIn");

        volumeTarget = 1;
    }

    public void PlayOneShot(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }


    bool last;
    float lastTarget;

    void Update()
    {
        if (musicSource.volume != volumeTarget)
        {
            musicSource.volume = Mathf.MoveTowards(musicSource.volume, volumeTarget, Time.deltaTime);
        }

        if(musicSource.clip != (good ? currentSong.goodPart : currentSong.badPart))
        {
            if(!last)
            {
                last = true;
                lastTarget = volumeTarget;
            }

            volumeTarget = 0;

            if(musicSource.volume == 0)
            {
                musicSource.clip = good ? currentSong.goodPart : currentSong.badPart;
                musicSource.Play();
                last = false;
                volumeTarget = lastTarget;
            }

            Debug.Log(musicSource.clip);
            Debug.Log(good ? currentSong.goodPart : currentSong.badPart);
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
    public string name;
    public AudioClip goodPart;
    public AudioClip badPart;
}
