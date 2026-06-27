using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DangersTrigger : MonoBehaviour
{
    [SerializeField]
    [Header("Tipo de Partícula")]
    GameObject _particle;
    MeshRenderer _mesh;
    public GameObject activeExplosion;  
    Collider _collider;
    AudioSource _audioSource;

    void Awake()
    {
        _collider = GetComponent<Collider>();
        _mesh = this.GetComponent<MeshRenderer>();
        _audioSource = GetComponent<AudioSource>();
        this.GetComponent<DangersTrigger>().enabled = false;
    }

    void OnEnable()
    {
        _audioSource.Play();
        activeExplosion.SetActive(true);
        _particle.SetActive(true);
        _mesh.enabled = false;
        _collider.enabled = false;
   
    }

 
}
