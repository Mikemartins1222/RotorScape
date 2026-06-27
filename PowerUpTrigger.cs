using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpTrigger : MonoBehaviour
{
    [SerializeField]
    [Header("Tipo de Partícula")]
    GameObject _particle;

    MeshRenderer _mesh;

    Collider _collider;

    [SerializeField]
    [Header("Marcar se a caixa não deve ter nada dentro")]
    bool _isEmpty;
    
    [SerializeField]  
    [Header("Lista dos PowerUps Randomicos")]
    List<GameObject> _powerUpsList; 
   
    
    void Awake()
    {
       _mesh =  transform.GetChild(0).GetComponent<MeshRenderer>();  
       _collider = GetComponent<Collider>();
    }
    void Start()
    {
        
        foreach(GameObject powerUp in _powerUpsList)
        {
            powerUp.SetActive(false);
        }
       
        _collider.enabled = false;
        _mesh.enabled = false;
        _particle.SetActive(true);
        
        if(!_isEmpty)
        {
            GetRandomPowerUp();
        }
        StartCoroutine(timeToDisable());
    }

    void GetRandomPowerUp()
    {
        
        // Probabilidade dos PowerUps
        // 20 = 100%
        // 5/20Demais itens
        // 25% para cada item


        var indexItem = Random.Range(0, _powerUpsList.Count-1);
        foreach(GameObject powerUp in _powerUpsList)
        {
            powerUp.SetActive(false);
        }
        
       _powerUpsList[indexItem].SetActive(true);
       Item _item = _powerUpsList[indexItem].GetComponent<Item>(); 
       
       if(_item.nameItem != "AirSupply" && _item.nameItem != "Artillery")
       {
            _item.count = Random.Range(1,3);
       }
       else if (_item.nameItem == "AirSupply" || _item.nameItem == "Artillery")
       {
             _item.count = 1;
       }
       
    }

    IEnumerator timeToDisable()
    {
        yield return new WaitForSeconds(1f);
        _particle.SetActive(false);
        
    }

}
