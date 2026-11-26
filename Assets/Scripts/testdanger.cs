using UnityEngine;

public class testdanger : MonoBehaviour
{
    private float damageamount = 20f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Playerhealth playerhealth = other.GetComponent<Playerhealth>();
            if(playerhealth != null)
            {
                playerhealth.Takedamnage(damageamount);
            }
        }
    }
}
