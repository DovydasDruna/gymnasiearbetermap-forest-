using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance {  get; private set; }

    [Header("UI setting")]
    [SerializeField] private TextMeshProUGUI Lvldisplay;
    [SerializeField] private GameObject pausemenupanel;
    [SerializeField] Slider hpslider;
    [SerializeField] Slider staminaslider;

    private int lastsceneIndex= -1;
    private bool isPaused= false;

    protected virtual void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    protected virtual void Update()
    {
        int currentsceneindex = SceneManager.GetActiveScene().buildIndex;

        if(currentsceneindex != lastsceneIndex)
        {
            lastsceneIndex = currentsceneindex;
            UpdateLvlindex(currentsceneindex);
            ResetplayerStats();
        }

        if(Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
    public void Teleportplayer(Transform spawnpoint)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player != null && spawnpoint != null)
        {
            CharacterController characterController= player.GetComponent<CharacterController>();
            if(characterController != null )
            {
                characterController.enabled = false;
            }

            player.transform.position = spawnpoint.position;
            player.transform.rotation = spawnpoint.rotation;

            if(characterController != null)
            {
                characterController.enabled=true;
            }

            Playerhealth playerhealth = player.GetComponent<Playerhealth>();
            if(playerhealth != null)
            {
                playerhealth.setspawnpoint(spawnpoint);
            }
            ResetplayerStats();
        }
        else
        {
            Debug.Log("Gamemanager could not finde player or spawn point");
        }
    }
    public void Loadnextlvl()
    {
        int nextscene= SceneManager.GetActiveScene().buildIndex+1;

        if(nextscene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextscene);
        }
        else
        {
            SceneManager.LoadScene(0);
            Debug.Log("Every lvl compelete.");
        }

    }
   
    public virtual void StartlvlObstacle()
    {
        //:)
    }
    private void UpdateLvlindex(int sceneindex)
    {
        if(Lvldisplay != null)
        {
            if(sceneindex == 0)
            {
                Lvldisplay.text = "";
            }
            else
            {
                Lvldisplay.text= "Level " + sceneindex; 
            }
        }
    }
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if(pausemenupanel != null)
        {
            pausemenupanel.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void ResumeGame()
    {
        isPaused= false;
        Time.timeScale = 1f;

        if(pausemenupanel!= null)
        {
            pausemenupanel.SetActive(false);    
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void Returntomainmenu()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (pausemenupanel != null)
        {
            pausemenupanel.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(0);
    }
    public void ResetplayerStats()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            Playerhealth playerhealth = player.GetComponent<Playerhealth>();
            if(playerhealth != null)
            {
                playerhealth.Resethealth(hpslider);
            }
            Movement movement = player.GetComponent<Movement>();
            if(movement != null)
            {
                movement.Resetstamina(staminaslider);
            }
        }
       
    }
}

