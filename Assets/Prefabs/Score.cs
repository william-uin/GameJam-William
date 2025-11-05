using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public GameObject gameManager;
    private GameManager game;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        game = gameManager.GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<TextMeshProUGUI>().text = $"Score: {game.score}";
    }
}
