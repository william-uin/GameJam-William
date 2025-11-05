using Unity.VisualScripting;
using UnityEngine;

public class PathFollow : MonoBehaviour
{
    public GameObject nextWaypoint;
    public GameObject gameManager;
    private GameManager game;
    public float speed;
    public int cost;
    public int score;
    private int stage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        game = gameManager.GetComponent<GameManager>();
        game.IncreaseScore(-cost);
        stage = 1;
        nextWaypoint = GameObject.Find($"WP{stage}");
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Vector3.Distance(nextWaypoint.transform.position, transform.position) < .1)
        {
            stage++;
            if (stage == 8)
            {
                game.IncreaseScore(score);
                Destroy(gameObject);

            }
            else
                nextWaypoint = GameObject.Find($"WP{stage}");
        }
        transform.LookAt(nextWaypoint.transform);
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
