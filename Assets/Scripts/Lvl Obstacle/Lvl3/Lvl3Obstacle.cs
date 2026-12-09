using UnityEngine;

public class Lvl3Obstacle : GameManager
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Lvl 3 Obstacle")]
    [SerializeField] public Transform spawnpoint;
    protected override void Awake()
    {
        
    }
    void Start()
    {
        if(instance != null)
        {
            instance.Teleportplayer(spawnpoint);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void StartlvlObstacle()
    {

    }
}
