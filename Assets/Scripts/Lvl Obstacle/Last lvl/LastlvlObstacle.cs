using System.Collections.Generic;
using UnityEngine;

public class LastlvlObstacle : GameManager
{
    [Header("Lastlvl Settign")]
    [SerializeField] public Transform spawnpoint;
    [SerializeField] public List<SBsnake> sbsnakeslist = new List<SBsnake>();
    protected override void Awake()
    {

    }
    void Start()
    {
        if (instance != null)
        {
            instance.Teleportplayer(spawnpoint);
        }
        StartlvlObstacle();
    }
    public override void StartlvlObstacle()
    {
        
    }
    protected override void Update()
    {
        base.Update();
        if(sbsnakeslist != null && sbsnakeslist.Count != 0)
        {
            Vector3 center = Centerpoint();

            foreach(SBsnake snake in sbsnakeslist)
            {
                if(snake != null)
                {
                    snake.Movesnake(center);
                }
            }
        }   
    }
    public Vector3 Centerpoint()
    {
        Vector3 sbsnakesum = Vector3.zero;
        if (sbsnakeslist != null && sbsnakeslist.Count != 0f)
        {
            foreach (SBsnake snake in sbsnakeslist)
            {
                sbsnakesum += snake.transform.position;
            }
        } 
        
        Vector3 centetpoint =  sbsnakesum/ sbsnakeslist.Count;   
        return centetpoint;
    }
    private void OnDrawGizmos()
    {
        if (sbsnakeslist == null || sbsnakeslist.Count == 0) return;
         
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(Centerpoint(), 0.3f);
    }
}
