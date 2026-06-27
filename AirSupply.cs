using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirSupply : MonoBehaviour
{
    [SerializeField]
    [Header("Setar a caixa aqui")]
    GameObject _box; 
    
    Rigidbody _rb, _boxRb; 

    [SerializeField]
    [Header("Aceleração da gravidade artificial")]
    float _artifialGravity;

    public bool _isParachuteDamaged;
    
    [SerializeField]
    [Header("Estados do Paraquedas Mesh")]
    GameObject _normalParachute, _damagedParachute;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _boxRb =  _box.GetComponent<Rigidbody>(); 
    }
    void Start()
    {
        _normalParachute.SetActive(true);
        _damagedParachute.SetActive(false);
        _rb.useGravity = false;
        _boxRb.useGravity = false;
    }

    void FixedUpdate()
    {
        if(!_isParachuteDamaged)
        {
            ParachuteStandardMoviment();
        }
        else
        {
            ParachuteDamagedMoviment();
        }
       
    }

    void ParachuteStandardMoviment()
    {
        _rb.velocity = new Vector3(0,-_artifialGravity,0);
        _boxRb.velocity = new Vector3(0,-_artifialGravity,0);
    }

    void ParachuteDamagedMoviment()
    {
        _normalParachute.SetActive(false);
        _damagedParachute.SetActive(true);
        _rb.useGravity = true;
        _boxRb.useGravity = true;
        
    } 

    void OnTriggerEnter(Collider collider)
    {
        if(collider.tag.Equals("PowerUp") || collider.tag.Equals("Item"))
        {
            _box.transform.parent = null;
            Destroy(gameObject);
            
        }else if(collider.tag.Equals("Landing") || collider.tag.Equals("NotLanding"))
        {
            Destroy(gameObject);
        }
    }

}
