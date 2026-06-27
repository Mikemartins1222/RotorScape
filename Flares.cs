using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flares : MonoBehaviour
{
    [Header("Tempo para o flare desativar")]
    [SerializeField]
    float _time;

    [Header("Velocidade da queda do Flare")]
    [SerializeField]
    float _flareGravity;
    
    public Transform spawnShootFrom;
    
    GameObject _flareParticle;
    // Futuramente dicionar  partícula do Flare aqui
    void OnEnable()
    {
        StartCoroutine(TimeToDisable(_time));
    }

    void Update()
    {
        FlareBehaviour();
    }

    void FlareBehaviour()
    {
        transform.position += -transform.up * _flareGravity * Time.deltaTime;
    }

        IEnumerator TimeToDisable(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
        
    }
}
