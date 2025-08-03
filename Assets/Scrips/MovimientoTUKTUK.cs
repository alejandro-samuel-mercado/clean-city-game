using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoTUKTUK : MonoBehaviour
{
    //Velocidad del vehiculo
    [SerializeField]
    private float speed = 10f;
    //Velocidad de rotacion del vehiculo
    [SerializeField]
    private float speedrotate = 100f;

    void Start()
    {
        
    }

    void Update()
    {
        //Mover vehiculo hacia adelante y atras
        transform.Translate(Vector3.forward * Time.deltaTime * speed * Input.GetAxis("Vertical"));
        //Genera un giro
        transform.Rotate(Vector3.up, speedrotate * Input.GetAxis("Horizontal") * Time.deltaTime);
    }
}