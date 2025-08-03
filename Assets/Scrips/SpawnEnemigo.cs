using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemigo : MonoBehaviour
{
    [SerializeField]
    private GameObject car1;
    [SerializeField]
    private GameObject car2;
    [SerializeField]
    private float iniTime;
    [SerializeField]
    private float repeat;
    [SerializeField]
    private int CarType;

    void Start()
    {
        if (CarType == 1)
        {
            InvokeRepeating("GenerarCar", iniTime, repeat);
        }
        else if (CarType == 2)
        {
            InvokeRepeating("GenerarCar", iniTime, repeat);
        }
    }

    public void GenerarCar()
    {
        if (CarType == 1)
        {
            Instantiate(car1, transform.position, transform.rotation);
        }
        else if (CarType == 2)
        {
            Instantiate(car2, transform.position, transform.rotation);
        }
    }
}