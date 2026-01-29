using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_TrafficLights : MonoBehaviour
{
    [SerializeField] private TMP_Text _countdownText;
    //[SerializeField] private TextMeshProUGUI _countdownText;

    public void CountDownScreen(float seconds)
    {
        _countdownText.SetText($"Il semaforo si aggiorna tra {seconds:F1} secondi!");
    }
}

// Con questo script faccio scrivere alla UI in run time un messaggio che restituisce il parametro seconds, ovvero il leftTime tempo rimanente.
