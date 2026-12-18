using System.Collections.Generic;
using UnityEngine;

public class SBsnake : MonoBehaviour
{
    [Header("Steering Behaviors Setting")]
    [SerializeField] public float speed = 3f;
    [SerializeField] public float damage = 100f;
    [SerializeField] public float mindistocenterpooint = 1.5f;
    [SerializeField] public GameObject player;
    [Header("Obstacle Detecting")]
    [SerializeField] public float detectdistance = 3f;
    [SerializeField] public LayerMask obstacleMask;

    private LastlvlObstacle lvlmanager;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        lvlmanager = FindFirstObjectByType<LastlvlObstacle>();
        if(lvlmanager != null)
        {
            lvlmanager.Registersnake(this);
        }
    }
    public void Movesnake(Vector3 centerpoint)
    {
        if (player == null) return;

        Ray ray = new Ray(transform.position + Vector3.up * 0.5f, transform.forward);
        bool hitobstacle = false;

        if (Physics.SphereCast(ray, 0.8f, detectdistance, obstacleMask)) 
        {
            hitobstacle = true;
        }
        Vector3 gruopdirection;

        if(hitobstacle == true)
        {
            gruopdirection = Sepration(centerpoint);
        }
        else 
        {
            gruopdirection = Cohesion(centerpoint);
        }
        Vector3 finaldirection = (Seek() + gruopdirection *1.5f).normalized;
        if(finaldirection.magnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(finaldirection);
            transform.position += finaldirection * speed * Time.deltaTime;  
        }
        if(Terrain.activeTerrain != null)
        {
            Vector3 position = transform.position;
            position.y = Terrain.activeTerrain.SampleHeight(position) + 0.15f;
            transform.position = position;
        }
    }
    public Vector3 Seek()
    {
        Vector3 desiredvelocity = player.transform.position - transform.position;
        desiredvelocity = Vector3.ProjectOnPlane(desiredvelocity, Vector3.up);
        return desiredvelocity.normalized;
    }
    public Vector3 Cohesion(Vector3 centerpoint)
    {
        Vector3 tocenterpoint = Vector3.ProjectOnPlane(centerpoint - transform.position, Vector3.up);
        if(tocenterpoint.magnitude < mindistocenterpooint)
        {
            return Vector3.zero;
        }
        return tocenterpoint.normalized;
    }
    public Vector3 Sepration(Vector3 centerpoint)
    {
        Vector3 fromcenterpoint = Vector3.ProjectOnPlane(transform.position - centerpoint, Vector3.up);
        return fromcenterpoint.normalized;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Touced player");
            Playerhealth playerhealth = other.GetComponent<Playerhealth>();
            if (playerhealth != null)
            {
                playerhealth.Takedamnage(damage);
            }
        }   
    }
}

