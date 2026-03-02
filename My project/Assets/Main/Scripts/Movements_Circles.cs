using UnityEngine;

public class MovimientoObstaculo : MonoBehaviour
{
    [SerializeField] private float _distancia = 0.5f;  // Qué tan lejos llega a los lados
    [SerializeField] private float _velocidad = 0.5f;    // Qué tan rápido se mueve
    
    private Vector3 _posicionInicial;

    void Start()
    {
        // Guardamos la posición donde pusiste el círculo en el editor
        _posicionInicial = transform.position;
    }

    void Update()
    {
        // Calculamos el desplazamiento usando el tiempo y la función Seno
        float desplazamientoX = Mathf.Sin(Time.time * _velocidad) * _distancia;
        
        // Aplicamos el movimiento partiendo de la posición original
        transform.position = _posicionInicial + new Vector3(desplazamientoX, 0, 0);
    }
}