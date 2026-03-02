using UnityEngine;

public class RotacionObstaculo : MonoBehaviour
{
    [SerializeField] private float _velocidadGiro = 100f;

    void Update()
    {
        // Gira el objeto en el eje Z (el que lo hace rotar en 2D)
        transform.Rotate(0, 0, _velocidadGiro * Time.deltaTime);
    }
}

