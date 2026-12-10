using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public AudioClip song;

    void Start()
    {
        AudioManager.Instance.FadeInSong(song);
    }

    public void LoadGame()
    {
        AudioManager.Instance.FadeOutMusic();
        TransitionManager.Instance.SetCurtain(true, () => LoadScene("Main"));
    }

    void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
        TransitionManager.Instance.SetCurtain(false);
    }
}
