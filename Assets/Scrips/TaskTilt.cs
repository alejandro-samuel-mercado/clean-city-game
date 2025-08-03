using UnityEngine;

public class TaskTilt : MonoBehaviour
{
    public Transform lona; // Lona que se inclina
    public float sensibilidad = 5f; // Sensibilidad al inclinar

    private Vector3 inclinacionInicial;

    void Start()
    {
        inclinacionInicial = lona.localRotation.eulerAngles;
    }

    void Update()
    {
        // Detectar inclinación del dispositivo
        Vector3 inclinacion = Input.acceleration;

        // Aplicar inclinación en la lona (ajustar ejes según necesidad)
        lona.localRotation = Quaternion.Euler(
            inclinacionInicial.x + inclinacion.x * sensibilidad,
            inclinacionInicial.y,
            inclinacionInicial.z + inclinacion.y * sensibilidad
        );
    }
}
