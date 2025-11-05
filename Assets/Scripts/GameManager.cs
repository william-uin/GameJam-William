using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int startingValue;
    public int score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = startingValue;
    }
    public void IncreaseScore(int value)
    {
        score += value;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
