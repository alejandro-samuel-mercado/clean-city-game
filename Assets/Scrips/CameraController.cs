using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player; // Arrastra aquí al jugador
    public float sensibilidad = 0.1f; // Sensibilidad para la rotación
    public float distancia = 5f; // Distancia de la cámara al jugador
    public float altura = 2f; // Altura de la cámara respecto al jugador

    private Vector3 offset; // Offset de la cámara respecto al jugador

    void Start()
    {
        // Calcula el offset inicial basado en la posición inicial de la cámara
        offset = new Vector3(0, altura, -distancia);
    }

    void LateUpdate()
    {
        // Actualiza la posición de la cámara para seguir al jugador
        Vector3 posicionObjetivo = player.position + offset;
        transform.position = posicionObjetivo;

        // Detecta si hay un toque en la pantalla
        if (Input.touchCount == 1)
        {
            Touch toque = Input.GetTouch(0);

            if (toque.phase == TouchPhase.Moved)
            {
                // Rotar la cámara con el movimiento del dedo
                float rotacionHorizontal = toque.deltaPosition.x * sensibilidad;
                float rotacionVertical = -toque.deltaPosition.y * sensibilidad;

                // Aplicar la rotación alrededor del jugador
                transform.RotateAround(player.position, Vector3.up, rotacionHorizontal);
                transform.RotateAround(player.position, transform.right, rotacionVertical);

                // Ajustar el offset para mantener la distancia actual
                offset = transform.position - player.position;
            }
        }

        // La cámara siempre debe mirar hacia el jugador
        transform.LookAt(player.position + Vector3.up * altura / 2);
    }
}
