using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetLineRenderer : MonoBehaviour
{
    
    LineRenderer _lineRenderer;
    
    [SerializeField]
    [Header("Passe aqui os pontos de ligação entre a linha")]
    Transform[] _linePointPositions;
    
    void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }
    void Start()
    {
        _lineRenderer.positionCount = _linePointPositions.Length;
    }

    // Update is called once per frame
    void Update()
    {
        
        for(int i = 0; i < _linePointPositions.Length; i++)
        {
            _lineRenderer.SetPosition(i, _linePointPositions[i].position);
        }
        
    }
}
