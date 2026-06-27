using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "healthattributes", menuName = "Health/NewHealth")]
public class EnemyHealthObject : ScriptableObject
{
    [Header("Quantidade de vida do objeto")]
    public float scriptableLife;
}
