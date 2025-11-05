using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tower : MonoBehaviour
{
    public float DetectionRadius;
    public float reloadTime;
    // private float reloadTimeRemaining;
    public GameObject Projectile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // SphereCollider detector = gameObject.AddComponent(typeof(SphereCollider)) as SphereCollider;
        // detector.isTrigger = true;
        // detector.radius = DetectionRadius;
        // detector.center = Vector3.zero;
        InvokeRepeating("Shoot", 0f, reloadTime);
    }
    private List<GameObject> InRange = new List<GameObject>();
    void Shoot()
    {
        if (InRange.Count > 0)
        {
            Vector3 selfPos = transform.position;
            Quaternion selfRot = transform.rotation;
            GameObject collision = InRange[0];
            if (collision != null)
            {
                GameObject projectile = Instantiate(Projectile, selfPos, selfRot);
                projectile.GetComponent<Projectile>().target = collision;
            }
            else
            {
                InRange.Remove(collision);
            }
        }
        
    }
    public void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Mob"))
        {
            InRange.Add(collision.gameObject);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Mob"))
        {
            InRange.Remove(other.gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        // reloadTimeRemaining -= Time.deltaTime;
    }
}
