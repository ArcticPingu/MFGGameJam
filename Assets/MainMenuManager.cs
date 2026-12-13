using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GamePlaySong song;
    public Material mat;

    void Start()
    {
        AudioManager.Instance.SetSong(song);
        AudioManager.Instance.SetGood(true);
        AudioManager.Instance.FadeInMusic();

        if(mat != null)
        {
            mat.SetFloat("_Strength", 0);
        }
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
