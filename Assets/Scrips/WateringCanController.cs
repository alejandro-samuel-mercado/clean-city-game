
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WateringCanController : MonoBehaviour
{
    private ParticleSystem sistemaDeParticulas; // Referencia al sistema de partículas
    private ParticleSystem.MainModule particulasMain; // Configuración principal del sistema de partículas
    private bool regaderaActiva = false; // Indica si se está usando la regadera

    public float velocidadBase = 5f; // Velocidad base del agua
    public float velocidadMaxima = 15f; // Velocidad máxima del agua
    public float sensibilidadGiroscopio = 2f; // Sensibilidad para ajustar el ángulo

    private void Start()
    {
        // Obtener el sistema de partículas del objeto hijo
        sistemaDeParticulas = GetComponentInChildren<ParticleSystem>();

        if (sistemaDeParticulas != null)
        {
            particulasMain = sistemaDeParticulas.main;

            // Detener el sistema de partículas al inicio
            sistemaDeParticulas.Stop();
        }

        // Activar el giroscopio si está disponible
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
        else
        {
            Debug.LogWarning("El dispositivo no soporta giroscopio.");
        }
    }


    private void Update()
    {
        // Control del sistema de partículas mientras la regadera está activa
        if (regaderaActiva && sistemaDeParticulas != null)
        {
            // Ajustar el ángulo del agua con el giroscopio
            AjustarAnguloConGiroscopio();

            // Ajustar el alcance del agua basado en la inclinación
            AjustarAlcance();
        }
    }

    // Método para activar la regadera
    public void ActivarRegadera()
    {
        if (sistemaDeParticulas != null)
        {
            sistemaDeParticulas.Play();
            regaderaActiva = true;
            Debug.Log("Regadera activada.");
        }
    }

    // Método para desactivar la regadera
    public void DesactivarRegadera()
    {
        if (sistemaDeParticulas != null)
        {
            sistemaDeParticulas.Stop();
            regaderaActiva = false;
            Debug.Log("Regadera desactivada.");
        }
    }

    // Ajustar el ángulo del agua usando el giroscopio
    private void AjustarAnguloConGiroscopio()
    {
        Quaternion actitud = Input.gyro.attitude;
        Vector3 rotacionGiroscopio = actitud.eulerAngles;

        // Ajustar la rotación del objeto basado en el giroscopio
        transform.localRotation = Quaternion.Euler(
            rotacionGiroscopio.x * sensibilidadGiroscopio,
            rotacionGiroscopio.y * sensibilidadGiroscopio,
            0f
        );
    }

    // Ajustar el alcance del agua según la inclinación
    private void AjustarAlcance()
    {
        float inclinacion = Mathf.Abs(Input.gyro.gravity.y); // Usa la inclinación del dispositivo

        // Mapear la inclinación a un rango de velocidad
        float nuevaVelocidad = Mathf.Lerp(velocidadBase, velocidadMaxima, inclinacion);

        // Aplicar la nueva velocidad al sistema de partículas
        particulasMain.startSpeed = nuevaVelocidad;
    }
}
