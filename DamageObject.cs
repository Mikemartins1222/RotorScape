using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    [CreateAssetMenu(fileName = "damageattributes", menuName = "Damage/NewDamage")]
    public class DamageObject : ScriptableObject
    {
        [Header("Quantidade de dano que o objeto aplica")]
        public float scriptableDamage;
    }

