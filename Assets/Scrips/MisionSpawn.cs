using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MisionSpawn : MonoBehaviour
{
    [SerializeField]
    private GameObject iconoMision;
    private float speedY = 20f;
    [SerializeField]
    private Transform[] pos;
    private int cantPos;
    public int puntos = 0;
    public int contador = 0;


    void Start()
    {

    }

    void Update()
    {
        transform.Rotate(0, speedY * Time.deltaTime, 0);
        if (puntos == 3)
        {
            Destroy(gameObject);
        }
    }

    void Spawn()
    {
        cantPos = Random.Range(1, 15);
        if (contador != 2)
        {
            iconoMision.transform.position = pos[cantPos].position;
            contador++;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        puntos++;
        Spawn();
    }
}