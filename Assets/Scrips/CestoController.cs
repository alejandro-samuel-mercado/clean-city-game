using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CestoController : MonoBehaviour
{
    public Transform cesto; // Referencia al transform del cesto
    public float anguloLiberacion = 45f; // Ángulo mínimo para liberar basura
    public List<BasuraManager> basuras; // Lista de objetos basura dentro del cesto
    private bool giroscopioActivo = false;
 private Vector3 posicionInicial;
 private bool estaSosteniendo = false; 
    void Start()
    {
     posicionInicial = cesto.position;
        // Inicializar el giroscopio si el dispositivo lo soporta
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
        else
        {
            Debug.LogWarning("El dispositivo no soporta giroscopio.");
        }
    }

    void Update()

    {
  if (!estaSosteniendo)
        {
            cesto.position = new Vector3(cesto.position.x, posicionInicial.y, cesto.position.z);
        }


 if (Mathf.Abs(cesto.eulerAngles.x) > 20 || Mathf.Abs(cesto.eulerAngles.z) > 20)
        {
           
            cesto.DetachChildren();
        }


        if (giroscopioActivo)
        {
            // Usar el giroscopio para obtener la inclinación del cesto
            Vector3 inclinacion = Input.gyro.gravity;
            float anguloActual = Vector3.Angle(Vector3.up, inclinacion);

            // Liberar la basura si el ángulo supera el límite
            if (anguloActual > anguloLiberacion)
            {
                LiberarBasura();
            }
        }
    }
public void AgarrarCesto()
    {
        estaSosteniendo = true; // Activar el estado de "sosteniendo"
    }
public void SoltarCesto()
    {
        estaSosteniendo = false; // Desactivar el estado de "sosteniendo"
    }
    public void ActivarGiroscopio()
    {
        giroscopioActivo = true;
        Debug.Log("Giroscopio activado en CestoController.");
    }

    public void DesactivarGiroscopio()
    {
        giroscopioActivo = false;
        Debug.Log("Giroscopio desactivado en CestoController.");
    }

    private void LiberarBasura()
    {
        foreach (BasuraManager basura in basuras)
        {
            basura.LiberarBasura(); // Método para liberar cada basura
        }
       
    }
}

