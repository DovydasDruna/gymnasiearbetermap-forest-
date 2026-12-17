using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Lvl3Obstacle : GameManager
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Lvl 3 Obstacle")]
    [SerializeField] public Transform spawnpoint;
    [SerializeField] public GameObject snakeprefab;
    [SerializeField] public List<Transform> snakesapawnpoints;
    [SerializeField] public float cooldown = 2f;

    private Transform playertransform;
    protected override void Awake()
    {
        
    }
    void Start()
    {
        if(instance != null)
        {
            instance.Teleportplayer(spawnpoint);
        }
        StartlvlObstacle();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
    }
    public override void StartlvlObstacle()
    {
        StartCoroutine(Spawnsnake());
    }
    public IEnumerator Spawnsnake()
    {
        while(snakeprefab != null && snakesapawnpoints != null)
        {
            yield return new WaitForSeconds(cooldown);

            Transform randompoint = snakesapawnpoints[Random.Range(0, snakesapawnpoints.Count)];
            Instantiate(snakeprefab,randompoint.position,Quaternion.identity);
        }
    }
}
