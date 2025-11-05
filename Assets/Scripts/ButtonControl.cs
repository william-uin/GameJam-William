using UnityEngine;
using UnityEngine.UI;

public class ButtonControl : MonoBehaviour
{
    public int cost;
    public GameObject gameManager;
    private GameManager game;
    private Button button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = GetComponent<Button>();
        game = gameManager.GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (game.score < cost)
        {
            button.enabled = false;
        }
        if(game.score >= cost)
        {
            button.enabled = true;
        }
    }
}
