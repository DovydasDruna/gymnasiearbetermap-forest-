using UnityEngine;

public class Realtree : MonoBehaviour
{
    [Header("Tree setting")]
    [SerializeField] public Transform spawnpoint;

    private void Start()
    {
     
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            CharacterController cc= other.GetComponent<CharacterController>();
            if(cc != null)
            {
                cc.enabled = false;
                other.transform.position = spawnpoint.position;
                other.transform.rotation = Quaternion.identity;
                cc.enabled = true;
            }

        }
    }
}
