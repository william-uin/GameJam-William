using UnityEngine;

public class Spawner : MonoBehaviour
{
    // public GameObject SpawnLocationObject;
    public Transform SpawnLoaction;
    public GameObject gameManager;
    public GameManager game;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        game = gameManager.GetComponent<GameManager>();
        // SpawnLoaction = SpawnLocationObject.transform;       
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void Spawn(GameObject gameObject)
    {
        gameObject.GetComponent<PathFollow>().gameManager = gameManager;
        Instantiate(gameObject, new Vector3(12, -12, 13), new Quaternion());
        // gameObject.transform.position = SpawnLocation.transform.position;
    }
}
