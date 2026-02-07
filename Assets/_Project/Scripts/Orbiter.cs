using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orbiter : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform _core; // Massa centrale (pianeta, sole, palla ecc)
    [SerializeField] private Vector3 _offset = new Vector3(2f, 0f, 2f);
    [SerializeField] private float _radius = 2f; // Distanza orbitale
    [SerializeField] private float _speed = 1f; // Velocita' rotazione

    public Transform core
    {
        set { _core = value; }
    }

    private float _angle = 0f; // Angolo in radianti

    private void Update()
    {
        OrbiterLogic();
    }

    private Vector3 OrbiterLogic()
    {
        Vector3 orbit;
        _angle += _speed * Time.deltaTime; // Angolo che cresce nel tempo

        // Posizione lungo il "cerchio"
        float _xFocus = Mathf.Cos(_angle) * _radius;
        float _zFocus = Mathf.Sin(_angle) * _radius;

        orbit.x = _core.transform.position.x + _xFocus * _offset.x;// Aggiorno posizione satellite
        orbit.z = _core.transform.position.z + _zFocus * _offset.z;
        orbit.y = _core.transform.position.y;

        return orbit;
    }

    private void OnDrawGizmos()
    {
        if (!_core) return; // Se non assegno, non disegno nulla

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_core.position, _radius); // Disegno sfera metodo WireSphere centrata, con raggio orbitale
    }
}
