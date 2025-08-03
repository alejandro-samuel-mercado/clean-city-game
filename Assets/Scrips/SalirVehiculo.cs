using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SalirVehiculo : MonoBehaviour
{
    //Jugador
    public GameObject jugador;
    //Respawn
    public GameObject respawnVehiculePoint;
    //TUKTUK
    public GameObject tuktuk;
    public GameObject camaraVehiculo;
    public MovimientoTUKTUK controlvehiculo;

    void Start()
    {
        controlvehiculo = tuktuk.GetComponent<MovimientoTUKTUK>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Instantiate(jugador, respawnVehiculePoint.transform.position, respawnVehiculePoint.transform.rotation);
            jugador.SetActive(true);
            camaraVehiculo.SetActive(false);
            controlvehiculo.enabled = false;
        }
    }
}
