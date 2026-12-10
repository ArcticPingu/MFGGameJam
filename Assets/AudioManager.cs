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

    public AudioSource source;
    public AudioSource sfxSource;


    public void FadeInSong(AudioClip clip)
    {
        Debug.Log("Fade in" + clip);
        
        StartCoroutine(SongFadeIn(clip));
    }

    public void FadeOutMusic()
    {
        StartCoroutine(SongFadeIn(null));
    }

    IEnumerator SongFadeIn(AudioClip clip)
    {
        while(source.volume > 0 )
        {
            source.volume -= Time.deltaTime;
            yield return null;
        }

        source.clip = clip;

        if(clip != null)
        {
            source.Play();

            while(source.volume < 1 )
            {
                source.volume += Time.deltaTime;
                yield return null;
            }
        }

    }

    public void PlayOneShot(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
