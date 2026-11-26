using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalPortal : MonoBehaviour
{
    [Header("Portal setting")]
    public float rotationspeed = 100f;

    public void Update()
    {
        transform.Rotate(0,rotationspeed * Time.deltaTime,0);
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           if(GameManager.instance != null)
            {
                GameManager.instance.Loadnextlvl();
            }
        }
    }
}
