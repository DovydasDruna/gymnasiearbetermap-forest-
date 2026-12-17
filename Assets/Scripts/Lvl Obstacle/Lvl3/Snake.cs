using UnityEngine;

public class Snake : MonoBehaviour
{
    [Header("Snake setting")]
    [SerializeField] public float snakespeed = 4f;
    [SerializeField] public float snakedamage = 100f;
    [SerializeField] public Transform player;
    [SerializeField] private Vector3 sankeinput;
    void Start()
    {
        if(player == null)
        {
            GameObject playerobj = GameObject.FindGameObjectWithTag("Player");
            if(playerobj != null)
            {
                player = playerobj.transform;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        Killplayer();
    }
    public void Killplayer()
    {
        if(player != null)
        {
            Vector3 direction = (player.position- transform.position).normalized;
            direction = Vector3.ProjectOnPlane(direction, Vector3.up);
            transform.rotation = Quaternion.LookRotation(direction);    
            transform.position += direction * snakespeed * Time.deltaTime;
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Touced player");
            Playerhealth playerhealth = other.GetComponent<Playerhealth>();
            if (playerhealth !=null)
            {
                playerhealth.Takedamnage(snakedamage);
            }
        }
    }

}
