using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TrafficLights : MonoBehaviour
{
    [Header("Lights Settings")]
    [SerializeField] private Renderer _greenLight;
    [SerializeField] private Renderer _yellowLight;
    [SerializeField] private Renderer _redLight;

    [Header("Time Settings")]
    [SerializeField] private float _greenTime;
    [SerializeField] private float _yellowTime;
    [SerializeField] private float _redTime;

    [Header("UI")]
    [SerializeField] private UnityEvent<float> CountdownScreen;

    private void Start()
    {
        StartCoroutine(TrafficLightsSwitch());
    }

    private IEnumerator TrafficLightsSwitch()
    {
        while (true) // Ciclo infinito, avrei potuto fare una durata esplicita con una variabile float che interagisce con un float X parametro in IEnumerator(?)
        {
            yield return StartCoroutine(LightsOn(_greenLight, Color.green, _greenTime)); // Aspetta che LightsOn finisca, poi fai...
            yield return StartCoroutine(LightsOn(_yellowLight, Color.yellow, _yellowTime)); // Same here prof!
            yield return StartCoroutine(LightsOn(_redLight, Color.red, _redTime)); // E dopo questo si ricomincia
        }
    }

    private IEnumerator LightsOn(Renderer lightRenderer, Color color, float duration)
    {
        // Inizio con i semafori neri simulando tutte le "luci" spente

        _greenLight.material.color = Color.black;
        _yellowLight.material.color = Color.black;
        _redLight.material.color = Color.black;

        // Uso il parametro lightRenderer della coroutine, generico con renderer e colore, variando il colore in base alla "chiamata" colori.

        lightRenderer.material.color = color;

        // Setto un countdown interno alla corutine

        float leftTime = duration; // Parto da tempo totale
        while (leftTime > 0) // Finche' non arrivo a zero
        {
            CountdownScreen?.Invoke(leftTime); // Se CountdownScreen != null, allora chiama CountdownScreen.Invoke(leftTime)
            yield return null; // Aspetto un frame
            leftTime -= Time.deltaTime; // Tempo passato sottratto dall'ultimo frame
        }
    }
}
