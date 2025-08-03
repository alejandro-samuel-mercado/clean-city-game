using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemiMove : MonoBehaviour
{
    public float speedZ = 10f;
    public Transform ruta;

    void Start()
    {
        transform.LookAt(new Vector3(ruta.position.x, transform.position.y, ruta.position.z));
    }

    void Update()
    {
        transform.Translate(new Vector3(0, 0, speedZ * Time.deltaTime));
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.tag == "RutaEnemigo")
        {
            ruta = other.gameObject.GetComponent<RutaEnemigo>().nexPoint;
            transform.LookAt(new Vector3(ruta.position.x, transform.position.y, ruta.position.z));
        }

        if (other.tag == "EliminadorEnemigos")
        {
            Destroy(gameObject);
        }
    }
}