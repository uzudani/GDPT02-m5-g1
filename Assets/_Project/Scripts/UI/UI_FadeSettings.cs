using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_FadeSettings : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _fadeSpeed = 1f;

    private bool _isFadeIn = false; // Prossimo Fade verso dentro o fuori? false = prossimo alpha a 1 (FadeIn) true = viceversa
    private Coroutine _fadeCorutine; // Riferimento corutine

    // Ho un oggetto UI(CanvasGroup) e uno stato che mi dice se devo farlo apparire o sparire, più un riferimento all’animazione in corso 

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = _canvasGroup.alpha; // Alpha di partenza
        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime * _fadeSpeed;
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time);
            yield return null;
        }
        _canvasGroup.alpha = targetAlpha;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            if (_fadeCorutine != null) StopCoroutine(_fadeCorutine); // Se ho un fade in corso lo interrompo

            float targetAlpha = _isFadeIn ? 0f : 1f; // Se _isFadeIn e' true fade out (0) e viceversa
            _fadeCorutine = StartCoroutine(FadeTo(targetAlpha)); // Avvio corutine verso il nuovo target
            _isFadeIn = !_isFadeIn; // Inversione di flag, al prossimo input fara' operazione opposta 
        }
    }
}

//======================================================= LUCA ESEMPIO LEZIONE
//[SerializeField] CanvasGroup myCanvas;

//bool isOn = true;

//private void Start()
//{
//    ToggleCanvas(isOn);
//}
//private void Update()
//{
//    if (Input.GetKeyDown(KeyCode.Space))
//    {
//        isOn = !isOn;
//        ToggleCanvas(isOn);
//    }
//}

//void ToggleCanvas(bool value)
//{
//    myCanvas.alpha = value ? 1 : 0;
//    myCanvas.interactable = value;
//    myCanvas.blocksRaycasts = value;
//}

//private void Start()
//{
//    myCanvas.alpha = 0;
//    myCanvas.interactable = false;
//    myCanvas.blocksRaycasts = false;
//}
