using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using TMPro;

public class LastlvlObstacle : GameManager
{
    [Header("Lastlvl Settign")]
    [SerializeField] public Transform spawnpoint;
    [SerializeField] public List<SBsnake> sbsnakeslist = new List<SBsnake>();
    [SerializeField] public float timer = 30f;
    [SerializeField] public GameObject sbsnakes;
    [SerializeField] public Transform sbsnakespawner;

    [Header("Timer Setting")]
    [SerializeField] public float lvltimer = 10f;
    [SerializeField] public GameObject portalprefab;
    [SerializeField] public Transform portalspawnpoint;
    [SerializeField] public TextMeshProUGUI timerdisplay;

    protected override void  Awake()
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
        if(sbsnakespawner != null && sbsnakes !=null)
        {
            Instantiate(sbsnakes, sbsnakespawner.position, Quaternion.identity);
        }
        StartCoroutine(Lvltimer(lvltimer));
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
    private IEnumerator Lvltimer(float timer)
    {
        
        while(timer > 0f)
        {
            if(timerdisplay != null)
            {
                timerdisplay.text = "Timer left until portal spawns: " + Mathf.CeilToInt(timer);
            }
            Debug.Log("Timer left untill portal appears"+ timer);
            yield return  new WaitForSeconds(1f);
            timer -= 1f;
        }
        if(timerdisplay != null)
        {
            timerdisplay.text = "Portal spawned";
        }

        Debug.Log("Portal appearing");
        if(portalprefab != null && portalspawnpoint != null)
        {
            Instantiate(portalprefab, portalspawnpoint.position, portalspawnpoint.rotation);
        } 
    }
    public void Registersnake(SBsnake snake)
    {
        if(snake != null && !sbsnakeslist.Contains(snake))
        {
                sbsnakeslist.Add(snake);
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
    //private void OnDrawGizmos()
    //{
    //    if (sbsnakeslist == null || sbsnakeslist.Count == 0) return;
         
    //    Gizmos.color = Color.yellow;
    //   Gizmos.DrawSphere(Centerpoint(), 0.3f);
    //}
    
}
