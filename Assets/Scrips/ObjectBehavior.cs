using System.Collections;
using UnityEngine;

public class ObjectBehavior : MonoBehaviour
{
    private Rigidbody rb; // Componente Rigidbody del objeto

    [Header("Configuración de Tiempos")]
    public float tiempoMin = 30f; // Tiempo mínimo entre eventos
    public float tiempoMax = 300f; // Tiempo máximo entre eventos

    [Header("Configuración del Campo de Visión")]
    public float anguloVision = 60f; // Campo de visión del jugador en grados

    private bool yaRotado = false; // Para evitar múltiples rotaciones

    private void Start()
    {
        // Obtener el Rigidbody del objeto
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Configurar el Rigidbody
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeAll; // Congelar movimiento y rotación inicialmente

        // Iniciar el ciclo de verificación
        StartCoroutine(VerificarEstado());
    }

    private IEnumerator VerificarEstado()
    {
        while (true)
        {
            // Esperar un tiempo aleatorio
            float tiempoEspera = Random.Range(tiempoMin, tiempoMax);
            yield return new WaitForSeconds(tiempoEspera);

            // Verificar si el jugador NO está viendo el objeto
            if (!EstaSiendoVistoPorJugador() && !yaRotado)
            {
                // Activar la rotación de 90° en el eje X
                RotarObjeto90EnX();
            }
        }
    }

    private bool EstaSiendoVistoPorJugador()
    {
        Camera camaraJugador = Camera.main; // Obtener la cámara principal
        Vector3 direccionAlObjeto = transform.position - camaraJugador.transform.position;

        // Verificar si el objeto está dentro del campo de visión
        float angulo = Vector3.Angle(camaraJugador.transform.forward, direccionAlObjeto);

        if (angulo < anguloVision) // Si está dentro del campo de visión
        {
            // Realizar un Raycast para verificar si algo bloquea la visión
            Ray rayo = new Ray(camaraJugador.transform.position, direccionAlObjeto.normalized);
            if (Physics.Raycast(rayo, out RaycastHit hit))
            {
                if (hit.transform == transform)
                {
                    return true; // El jugador está viendo el objeto
                }
            }
        }

        return false; // El jugador no está viendo el objeto
    }

    private void RotarObjeto90EnX()
    {
        // Rotar el objeto 90° en el eje X
        transform.Rotate(-90f, 0f, 0f);

        // Liberar restricciones físicas para permitir la caída
        rb.constraints = RigidbodyConstraints.None;

        yaRotado = true; // Marcar como rotado
    }
}

