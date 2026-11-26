using UnityEngine;

public class Lvl2Obstacle : GameManager
{
    [Header("Lvl 2 Obstacle")]
    [SerializeField] public Transform spawnpoint;
    [SerializeField] private Traptree[] traptrees;  
    
    protected override void Awake()
    {
        
    }
    void Start()
    {
        if(instance != null&& spawnpoint!=null)
        {
            instance.Teleportplayer(spawnpoint);
        }
        StartlvlObstacle();
    }
    public override void StartlvlObstacle()
    {
        traptrees = FindObjectsByType<Traptree>();
        Randomizealltrees();
    }
    public void Randomizealltrees()
    {
        foreach(Traptree tree in traptrees)
        {
            int roll = Random.Range(0, 100);
            if(roll< 50)
            {
                tree.Setbehaviour(Traptree.Treebehavior.Block);
            }
            else if (roll < 45)
            {
                tree.Setbehaviour(Traptree.Treebehavior.Kill);
            }
            else
            {
                tree.Setbehaviour(Traptree.Treebehavior.Fake);
            }
        }
    }
}
