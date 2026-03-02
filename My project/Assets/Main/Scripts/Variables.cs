using UnityEngine;
using TMPro;

public class Variables : MonoBehaviour
{
    [SerializeField] private Transform _transform;
    [SerializeField] private TMP_Text _uilabel;
    [SerializeField] private Rigidbody2D _rb20;
    [SerializeField] private float x;
    [SerializeField] private string _myname = "Miguel Angel";
    [SerializeField] private int _edad = 20;
    [SerializeField] private int _añoActual = 2026;


    private void Start()
    {
        _rb20.AddForce(new Vector3(x, 0f), ForceMode2D.Impulse);

        _transform.position = new Vector3(-12.37f, 7.32f, 0f);

    int _añoNacimiento = _añoActual - _edad;
        _uilabel.text = "Mi nombre es "  + (_myname) +  " y naci en el " + _añoNacimiento;

    }

}
