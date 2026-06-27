using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetAnimationByIndex : MonoBehaviour
{
    [Header("Passe o nome da animação")]
    [SerializeField]
    string _animName;
    [Header("Passe o index da animação")]
    [SerializeField]
    int _indexByAnimation;
    [Header("Passe o controlador da animação")]
    [SerializeField]
    Animator _anim;
    
    void Start()
    {
        _anim.SetInteger(_animName, _indexByAnimation);
    }

}
