using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviousPlayer : MonoBehaviour
{
    public float velocidadMovimiento = 5f; // Velocidad de movimiento
    public Transform camara; // Cámara principal (arrástrala al Inspector)
    public VirtualJoystick joystick; // Tu script de VirtualJoystick

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Leer las entradas del joystick
        float x = joystick.Horizontal(); // Movimiento en el eje horizontal
        float y = joystick.Vertical();   // Movimiento en el eje vertical

        // Calcular la magnitud del movimiento del joystick
        float magnitud = Mathf.Clamp01(new Vector2(x, y).magnitude);

        // **DEBUG**: Imprimir la magnitud en la consola
        Debug.Log("Magnitud del Joystick: " + magnitud);

        // Actualizar animación con la magnitud del movimiento
        anim.SetFloat("velocidad", magnitud);

        // Si no hay movimiento, detener el código de movimiento
        if (magnitud < 0.1f)
        {
            return;
        }

        // Calcular dirección de movimiento relativa a la cámara
        Vector3 direccion = camara.forward * y + camara.right * x;
        direccion.y = 0f; // Ignorar movimiento vertical

        // Mover al jugador en la dirección calculada
        transform.Translate(direccion.normalized * velocidadMovimiento * Time.deltaTime, Space.World);

        // Rotar el jugador hacia la dirección de movimiento
        transform.rotation = Quaternion.LookRotation(direccion);
    }
}


