using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StandardBullet : MonoBehaviour
{
    [Header("Velocidade do projétil")]
    [SerializeField]
    float _speed;

    [Header("Tempo para o projétil desativar")]
    [SerializeField]
    float _time;

    public ShootDirection shootDirection;

    [Header("Partícula da destruição")]
    public GameObject _particle;

    DamageInEnemyTrigger _damageInEnemyTrigger;

    [Header("Mesh do Projétil")]
    public GameObject mesh;

    Collider _collider;

    [SerializeField]
    PlayerMove _playerMove;

    [Header("Passar aqui o sprite do tiro")]
    [SerializeField]
    GameObject _shootSprite;

    void Awake()
    {
        _collider = GetComponent<Collider>();
        _damageInEnemyTrigger = GetComponent<DamageInEnemyTrigger>();
        _playerMove = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerMove>();
        
    }

    void OnEnable()
    {
       
         switch (_playerMove.yawHelicopter)
        {

            case PlayerMove.YawHelicopter.Front:
                shootDirection = ShootDirection.Down;
                _shootSprite.transform.eulerAngles = new Vector3(0,90,0);
                break;
            case PlayerMove.YawHelicopter.Left:
                
                //_shootSprite.transform.Rotate(0,90,90);
                shootDirection = ShootDirection.Backward;
                _shootSprite.transform.eulerAngles = new Vector3(0,90,90);
                break;
            case PlayerMove.YawHelicopter.Right:
                
                //_shootSprite.transform.Rotate(0,90,-90);
                shootDirection = ShootDirection.Forward;
                _shootSprite.transform.eulerAngles = new Vector3(0,90,-90);
                break;
        }

        _damageInEnemyTrigger.isImpacted = false;
        _collider.enabled = true;
        mesh.SetActive(true);
        _particle.SetActive(false);
        StartCoroutine(TimeToDisable(_time));

    }

    void Update()
    {
        if(!_damageInEnemyTrigger.isImpacted)
        {
            switch (shootDirection)
            {

            case ShootDirection.Forward:
                Forward();
                break;
            case ShootDirection.Backward:
                Backward();
                break;
            case ShootDirection.Down:
                Down();
                break;
            }
        }
        else if(_damageInEnemyTrigger.isImpacted)
        {
            StopCoroutine(TimeToDisable(_time));
            StartCoroutine(TimeToDisableAfterImpact());
        }

    }


    public void Down()
    {
        transform.position += -transform.up * _speed * Time.deltaTime;
    }

    public void Forward()
    {
        transform.position += transform.forward * _speed * Time.deltaTime;
    }

     public void Backward()
    {
        transform.position += -transform.forward * _speed * Time.deltaTime;
    }

    IEnumerator TimeToDisable(float time)
    {
        yield return new WaitForSeconds(time);
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
       
    }

    public IEnumerator TimeToDisableAfterImpact()
    {
        //Talvez sumir com a trail de forma suave
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(1f);
         gameObject.SetActive(false);
    }

    public enum ShootDirection
    {
        Forward,
        Backward,
        Down
    }

    
}
