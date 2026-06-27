using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class SoundFade : MonoBehaviour
{
    
    AudioSource _audioSource;
    
    [Header("Som mínimo do volume fade")]
    [SerializeField]
    float _minVolume;
    
    [Header("Som máximo do volume fade")]
    [SerializeField]
    float _maxVolume;
    float _t;
    float _volume;

    
    
    void Awake()
    {
        if(gameObject.GetComponent<AudioSource>() != null)
        {
            _audioSource = gameObject.GetComponent<AudioSource>();
        }
    }
    
    void Update()
    {
        FadeIn();
    }

    public void FadeIn()
    {
       if(_t < _maxVolume)
       {
            _t += Time.deltaTime / 2;
            _volume = math.lerp(_minVolume, _maxVolume, _t);
            _audioSource.volume = _volume;
            //Debug.Log($"VOLUME ATUAL DA MÚSICA{_volume}");
       }
 
    }



}
