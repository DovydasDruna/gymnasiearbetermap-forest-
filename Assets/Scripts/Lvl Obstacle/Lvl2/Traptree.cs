using System.Collections;
using UnityEngine;

public class Traptree : MonoBehaviour
{
    public enum Treebehavior { Block, Kill, Fake}
        
    [Header("Branch Setting")]
    public Transform branch;
    public Vector3 targetbranchscale = new Vector3(3.5f, 1f, 2f);
    public float blockspeed = 100f;
    public float killspeed = 18f;
    public float killdamage = 999f;

    [Header("Chance")]
    public float treeshakeduration = 0.8f;
    public float shakeamount = 0.08f;
    public int blockchanse = 40;
    public int killchance = 35;
    public float fakechance = 25;

    public Transform spawnpoint;

    private Treebehavior currentbehavior;
    private bool istriggered= false;
    private Vector3 initialscale;
    private Vector3 initialposition;
    private Quaternion initialrotation;

    private void Awake()
    {
        initialposition = transform.localPosition;
        if (branch!= null)
        {
            initialscale= branch.localScale;
        }
    }
    public void Setbehaviour(Treebehavior newtreebehaviour)
    {
        currentbehavior = newtreebehaviour;
        istriggered = false;

        if(branch != null)
        {
            branch.localScale = initialscale;
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (istriggered || !other.CompareTag("Player")) return;

        istriggered= true;
        StartCoroutine(Shakeandact(other));
    }
    public IEnumerator Shakeandact(Collider playercollider)
    {
        float timer = 0f;
        while(timer< treeshakeduration)
        {
            timer += Time.deltaTime;
            float zrotation = Random.Range(-shakeamount, shakeamount);
            float xrotation = Random.Range(-shakeamount, shakeamount);
            transform.localRotation = initialrotation* Quaternion.Euler(xrotation, 0f, zrotation);
            yield return null;
        }
        transform.localRotation = initialrotation;

        int chance = Random.Range(0, 100);
        if(chance < killchance)
        {
            currentbehavior = Treebehavior.Kill;
        }
        else if (chance < killchance + blockchanse)
        {
            currentbehavior= Treebehavior.Block;
        }
        else 
        {
            currentbehavior= Treebehavior.Fake;
        }


        if(currentbehavior== Treebehavior.Block)
        {
            Debug.Log("Blocking");
            StartCoroutine( Block());
                TPplayer(playercollider.gameObject);
        }
        else if( currentbehavior== Treebehavior.Fake)
        {
            Debug.Log("Faking");
            istriggered = false;    
            //
        }
        else if( currentbehavior== Treebehavior.Kill)
        {
            Debug.Log("Killing");
                  
            Kill(playercollider);
        }
    }
    
    private IEnumerator Block()
    {
        if(branch != null) {branch.localScale = targetbranchscale; }
        yield return new WaitForSeconds(Random.Range(1f,10f));
        if(branch != null) { branch.localScale = initialscale; }
        istriggered = false;
    }
    private void Kill(Collider playercollider)
    {
        if (branch != null) { branch.localScale = targetbranchscale; }
        if (playercollider != null)
        {  
            Playerhealth playerhealth = playercollider.GetComponent<Playerhealth>();
            if(playerhealth != null)
            {
                playerhealth.Takedamnage(killdamage);
            }
        }
    }
    private void TPplayer(GameObject player)
    {
        if(spawnpoint!= null && player!=null)
        {
            CharacterController characterController= player.GetComponent<CharacterController>();
            if(characterController != null )
            {
                characterController.enabled = false;
                player.transform.position = spawnpoint.transform.position;
                player.transform.rotation= spawnpoint.transform.rotation;
                characterController.enabled = true;
                Debug.Log("Tp player to spawnpoint");
            }
        }
    }
}
