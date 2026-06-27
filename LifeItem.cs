using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeItem : MonoBehaviour
{
    AudioSource _audioSource;
    MeshRenderer _meshRenderer;
    
    [SerializeField]
    GameObject _sPrite;

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _meshRenderer = GetComponent<MeshRenderer>();
    }
    
    public void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            Debug.Log("TOCAR SOM DE VIDA");
            _audioSource.Play();
            _sPrite.SetActive(false);
            
            if(GameDataManager.Instance != null)
            {
                GameDataManager.Instance.IncreaseLifeCounter();
                _meshRenderer.enabled = false;
                StartCoroutine(DestroyThis());
            }
        
        }
    }

    public IEnumerator DestroyThis()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
