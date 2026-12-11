using UnityEngine;

public class DiceUpgrade : MonoBehaviour
{
    public Sprite sprite;
    void Start()
    {
        // Destroy(gameObject);
        GameManager.Instance.UpgrateDice();
    }
}
