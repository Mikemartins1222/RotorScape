using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealthHelicopterFeedback : MonoBehaviour
{
    [SerializeField]
    [Header("Setar o helicóptero do Player")]
    GameObject _helicopter;
    [SerializeField]
    [Header("Adicionar Partícula de Fogo Aqui")]
    ParticleSystem _smokeParticle;
    AudioSource _engineSound;
    AudioSource _explosionSound;
    float _pitchEngine;

    float _tempTime;
    
    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;

    UIMissionFeedBack _uIMissionFailedFeedBack;

    bool _isStartEngine;
    void Awake()
    {
       _helicopter = GameObject.Find("PlayerHelicopterPivot");
       _uIMissionFailedFeedBack = GameObject.Find("WinOrLoseFeedBack").GetComponent<UIMissionFeedBack>();
       _engineSound = _helicopter.GetComponent<AudioSource>();
    }

    void Start()
    {
        _isStartEngine = true;
        _lightExplosion.SetActive(false);
        //_engineSound.pitch = 1f;
        _smokeParticle.Stop();

       // sadads
    }

    void Update()
    {
        if(_isStartEngine)
        {
             StartHelicopterEngine();
        }
       
    }

    void StartHelicopterEngine()
    {
        
        if(_tempTime <= 1f)
        {
            _tempTime += Time.deltaTime;
            var pitchInterpolation = Mathf.Lerp(0, 1f, _tempTime);
            _engineSound.pitch = pitchInterpolation;
        }
        else
        {
            _isStartEngine = false;
        }
        
       
    }


    public void DestroyThisHelicopter(string message)
    {
        _helicopter.SetActive(false);
        _lightExplosion.SetActive(true);
        StartCoroutine(ExplosionLight());
        StartCoroutine(DeathTime(message));
    }

    public void HealthHelicopterFeedback(float newLife)
    {
        
        
        if(newLife > 100)
        {
             _engineSound.pitch = 1f;
            _smokeParticle.Stop();
        }
        else if(newLife < 100 && newLife > 0)
        {
             _engineSound.pitch = 0.80f;
             _smokeParticle.Play();
        }
        else if(newLife <= 0)
        {
            _engineSound.pitch = 0.56f;
        }
    }

    public IEnumerator ExplosionLight()
    {
        yield return new WaitForSeconds(0.5f);
        _lightExplosion.SetActive(false);
    }
    
    public IEnumerator DeathTime(string message)
    {
        if(GameStateManager.Instance.State != GameStateManager.GameState.Win)
        {
            StartCoroutine(_uIMissionFailedFeedBack.LoseFeedbackMessage(message));
            GameStateManager.Instance.State = GameStateManager.GameState.Lose;
        }

        yield return null;
    }
    
}
