using UnityEngine;
using UnityEngine.UI;
public class Playerhealth : MonoBehaviour
{
    [Header("Health setting")]
    [SerializeField] private float maxhealth = 100f;
    [SerializeField] private Slider hpslider;

    private float currentheath;
    private Transform currentspawnpoint;

    [Header("Spawn setting")]
    [SerializeField] private Transform spawnpoint;

    void Start()
    {
        currentheath = maxhealth;
        currentspawnpoint = spawnpoint;

        if(hpslider != null)
        {
            hpslider.maxValue=maxhealth;
            hpslider.value = maxhealth;
        }
    }

    public void Takedamnage(float damage)
    {
        currentheath -= damage;
        if(currentheath < 0f) { currentheath = 0f; }

        UpdatehealthUI();

        if(currentheath <= 0f)
        {
            Die();
        }
    }
    public void heal(float amount)
    {
        currentheath += amount;
        if(currentheath > maxhealth) {currentheath= maxhealth;}

        UpdatehealthUI();
    }
    public void setspawnpoint(Transform newspawnpoint)
    {
        currentspawnpoint= newspawnpoint;
    }
    public void Die()
    {
        currentheath = maxhealth;
        UpdatehealthUI();

        if(GameManager.instance != null && currentspawnpoint!= null)
        {
            GameManager.instance.Teleportplayer(currentspawnpoint);
        }
    }
    public void UpdatehealthUI()
    {
        if(hpslider!= null)
        {
            hpslider.value = currentheath;
        }
    }
    public void Resethealth(Slider slider = null)
    {
        if(slider != null)
        {
            hpslider = slider;
        }
        currentheath = maxhealth;
        if(hpslider != null)
        {
            hpslider.maxValue = maxhealth;
        }
        UpdatehealthUI();
    }
}
