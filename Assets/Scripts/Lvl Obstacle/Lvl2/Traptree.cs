using System.Collections;
using UnityEngine;

public class Traptree : MonoBehaviour
{
    public enum Treebehavior { Block, Kill, Fake}
    [Header("Branch Setting")]
    public Transform branch;
    public Vector3 targetbranchscale = new Vector3(3.5f, 1f, 1f);
    public float blockspeed = 6f;
    public float killspeed = 18f;
    public float killdamage = 999f;

    private Treebehavior currentbehavior;
    private bool istriggered= false;
    private Vector3 initialscale;
    private Collider branchcollider;

    private void Awake()
    {
        if(branch!= null)
        {
            initialscale= branch.localScale;
            branchcollider= branch.GetComponent<Collider>();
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
        if(currentbehavior== Treebehavior.Fake)
        {

        }
        else if( currentbehavior== Treebehavior.Kill)
        {
            StartCoroutine(ExtendBranch(killspeed, true, other));
        }
        else if (currentbehavior == Treebehavior.Block)
        {
            StartCoroutine(ExtendBranch(killspeed, true, other));
        }
    }
    public IEnumerator ExtendBranch(float speed,bool isdeangrous,Collider playercollider)
    {
        if(branch ==null) yield break;

        float t = 0f;
        bool hasdealtdamage = false;

        while(t < 1f)
        {
            t += Time.deltaTime * speed;
            branch.localScale = Vector3.Lerp(initialscale, targetbranchscale, t);

            if(isdeangrous && !hasdealtdamage &&branchcollider != null && playercollider != null)
            {
                if (branchcollider.bounds.Intersects(playercollider.bounds))
                {
                    hasdealtdamage= true;
                    Playerhealth playerhealth = playercollider.GetComponent<Playerhealth>();
                    if(playerhealth != null)
                    {
                        playerhealth.Takedamnage(killdamage);
                    }
                }
            } 
            yield return null;
        }
    }
}
