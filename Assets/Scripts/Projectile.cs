using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 5f;
    public GameObject target;
    public int damage;

    void Update()
    {
        try
        {
            transform.LookAt(target.transform);
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        catch
        {
            Destroy(gameObject);
        }
        
    }
}