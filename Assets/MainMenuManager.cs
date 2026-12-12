using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GamePlaySong song;

    void Start()
    {
        AudioManager.Instance.SetSong(song);
        AudioManager.Instance.SetGood(true);
        AudioManager.Instance.FadeInMusic();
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
