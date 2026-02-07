using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbiterManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Orbiter[] _satellites;
    [SerializeField] private Transform _center;

    private void Start()
    {
        StartCoroutine(SatelliteSystem());
    }
    private IEnumerator SatelliteSystem()
    {
        foreach (Orbiter satellite in _satellites)
        {
            if (satellite)
            {
                Orbiter newSatellite = Instantiate(satellite);
                newSatellite.transform.position = _center.position;
                newSatellite.GetComponent<Orbiter>().core = _center;
                yield return null;
            }
        }
    }
}
