using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;  

public class Lvl1Obstacle : GameManager
{
    [Header("Lvl 1 Obstacle")]
    public Transform spawnpoint;
    public float freezeduration = 7.0f;
    [SerializeField] private TextMeshProUGUI statustext;
    protected override void Awake()
    {

    }
    private void Start()
    {
        if(instance != null)
        {
            instance.Teleportplayer(spawnpoint);
        }
        StartlvlObstacle();
    }

    public override void StartlvlObstacle()
    {
        StartCoroutine(Disablecontrols());
    }
    private IEnumerator Disablecontrols()
    {
        GameObject player= GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            MonoBehaviour movementscript = player.GetComponent<Movement>();
            if (movementscript != null)
            {
                movementscript.enabled = false;

                while (!Istryingtomove())
                {
                    yield return null;
                }
                if(statustext!= null)
                {
                    statustext.text= ("Oops! Looks like the devs forgot to enable movement...");
                    statustext.gameObject.SetActive(true);
                }

                yield return new WaitForSeconds(freezeduration);

                movementscript.enabled=true;
                if (statustext != null)
                {
                    statustext.gameObject.SetActive(false);
                }
                Debug.Log("Devs forgot to enable movement");
            }

        }

    }
    private bool Istryingtomove()
    {
        if(Keyboard.current!= null)
        {
            return Keyboard.current.wKey.isPressed ||
                   Keyboard.current.aKey.isPressed ||
                   Keyboard.current.dKey.isPressed ||
                   Keyboard.current.sKey.isPressed;     
        }
        return false;
    }
}
