using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractuarVehiculo : MonoBehaviour
{
    //Jugador
    public GameObject jugador;
    //TUKTUK
    public GameObject tuktuk;
    public GameObject camaraVehiculo;
    public MovimientoTUKTUK controlvehiculo;
    //Scrips Complementarios
    public SalirVehiculo salir;
    public bool entrar;

    void Start()
    {
        camaraVehiculo.SetActive(false);
        controlvehiculo.enabled = false;
        jugador = GameObject.FindWithTag("Player");
        tuktuk = GameObject.FindWithTag("TUKTUK");
        controlvehiculo = tuktuk.GetComponent<MovimientoTUKTUK>();
    }

    void Update()
    {
        jugador = GameObject.FindWithTag("Player");
        if (Input.GetKeyDown(KeyCode.F))
        {
            entrarVehiculo();
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            entrar = true;
        }
    }

    public void entrarVehiculo()
    {
        if (entrar == true)
        {
            jugador.SetActive(false);
            camaraVehiculo.SetActive(true);
            controlvehiculo.enabled = true;
            salir.enabled = true;
            Destroy(jugador);
            entrar = false;
        }
    }
}
