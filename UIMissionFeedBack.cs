using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIMissionFeedBack : MonoBehaviour
{
   [Header("Componente de texto título")]
   [SerializeField]
   GameObject _textLose;
   
   [Header("Componente de texto da descrição")]
   [SerializeField]
   GameObject _textLoseBecause;

   [Header("Componente de texto da descrição")]
   [SerializeField]
   GameObject _textWin;

   [Header("Setar a velocidade para piscar o texto")]
   [SerializeField]
   float _timeBlink;
   bool _isBlink;
 
    void Start()
    {
         _textLose.SetActive(false);
        _textLoseBecause.SetActive(false);
        _textWin.SetActive(false);
        _isBlink = true;
    }

    public IEnumerator LoseFeedbackMessage(string _loseCause)
    {
        _textLoseBecause.GetComponent<Text>().text = _loseCause;
        
        while(_isBlink)
        {
            yield return new WaitForSeconds(_timeBlink);
            _textLose.SetActive(true);
            _textLoseBecause.SetActive(true);
           
            yield return new WaitForSeconds(_timeBlink);
            _textLose.SetActive(false);
            _textLoseBecause.SetActive(false);
        }
        
    }

    public IEnumerator WinFeedbackMessage(string _winCause)
    {
        _textWin.GetComponent<Text>().text = _winCause;
        
        while(_isBlink)
        {
            yield return new WaitForSeconds(_timeBlink);
            _textWin.SetActive(true);
          
            yield return new WaitForSeconds(_timeBlink);
            _textWin.SetActive(false);
        
        }
        
    }
}
