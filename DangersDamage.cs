using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DangersDamage : MonoBehaviour
{

    [SerializeField]
    [Header("Quem esse Perigo Afeta?")]
    string[] triggerName;
    
    bool isDamage;

    [SerializeField]
    [Header("Damage na Explosão")]
    float _damage;

    [SerializeField]
    [Header("Duração da Explosão")]
    float _time; 

    [SerializeField]
    [Header("Tempo para desativar o GameObject")]
    float _timeToInactive; 

    [SerializeField]
    [Header("Fonte de luz dinâmica da explosão")]
    GameObject _light;
void OnEnable()
{
     _light.SetActive(true);
    isDamage = true;
    StartCoroutine(ExplosionDuration(_time));
}

public void OnTriggerEnter(Collider other)
 {
    if(isDamage) 
    {
        if(other.tag.Equals(triggerName[0]))
        {
            if(other.GetComponent<PlayerLife>() != null)
            {
                  other.GetComponent<PlayerLife>().DecreaseLife(_damage);
                  Debug.Log("REDUZIR SÁUDE");

            }
        }
        else if(other.tag.Equals(triggerName[1]))
        {
                  other.GetComponent<Life>().DecreaseLife(_damage);  
        }
        else if(other.tag.Equals(triggerName[2]))
        {
                  other.GetComponent<Life>().DecreaseLife(_damage);
                  Debug.Log("REDUZIR SÁUDE");     
        }
        else if(other.tag.Equals(triggerName[3]))
        {
            if(other.GetComponent<DangersTrigger>() != null)
            {       
                  other.GetComponent<DangersTrigger>().enabled = true;
            }
        }
    }
        
 } 

 IEnumerator ExplosionDuration(float time)
 {
    yield return new WaitForSeconds(time);
    _light.SetActive(false);
    isDamage = false;
    yield return new WaitForSeconds(_timeToInactive);
    GameObject parent = transform.root.gameObject;
    Destroy(parent);
    
 }

    void OnDrawGizmos()
    {
       
           Gizmos.color = Color.red;
           Gizmos.DrawWireSphere(transform.position, transform.localScale.z);
        
    }
}
