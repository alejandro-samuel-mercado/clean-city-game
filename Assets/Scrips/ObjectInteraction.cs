using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class ObjectInteraction : MonoBehaviour
{
    private GameObject objetoSeleccionado; // Objeto que el jugador está sosteniendo
    private bool estaSosteniendo = false; // Indica si se está sosteniendo un objeto
    public Transform puntoSujecion; // Punto donde el objeto se "pega" (arrástralo en el Inspector)
 private bool giroscopioActivo = false;
   public CestoController cestoController;
   
    void Start()
    {
        // Activar el giroscopio si el dispositivo lo soporta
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
        // Verificar si se ha tocado la pantalla
        if (Input.touchCount > 0)
        {
            Touch toque = Input.GetTouch(0); // Obtener el primer toque en la pantalla

            if (toque.phase == TouchPhase.Began) // Cuando el toque comienza
            {
                // Si ya está sosteniendo un objeto, verificar si se tocó sobre el mismo para soltarlo
                if (estaSosteniendo && ObjetoSeleccionadoEsClickeado(toque))
                {
                    SoltarObjeto();
                }
                else if (!estaSosteniendo) // Si no está sosteniendo nada, intentar tomar un objeto
                {
                    IntentarTomarObjeto(toque);
                }
            }
        }

   if (giroscopioActivo && estaSosteniendo && objetoSeleccionado != null)
        {
            RotarObjetoConGiroscopio();
        }
    }

    private void IntentarTomarObjeto(Touch toque)
    {
        // Lanzar un rayo desde la posición del toque en la pantalla
        Ray rayo = Camera.main.ScreenPointToRay(toque.position);
        RaycastHit hit;

int capaInteractivo = LayerMask.GetMask("interactivo");

        if (Physics.Raycast(rayo, out hit, Mathf.Infinity, capaInteractivo)){
            // Verificar si el objeto tocado tiene el tag "Interactivo"
            if (hit.collider.CompareTag("Interactivo"))
            {
                objetoSeleccionado = hit.collider.gameObject;
                SostenerObjeto();
            }
        }
    }

    private bool ObjetoSeleccionadoEsClickeado(Touch toque)
    {
        // Lanzar un rayo desde la posición del toque en la pantalla
        Ray rayo = Camera.main.ScreenPointToRay(toque.position);
        RaycastHit hit;

        // Verificar si el rayo golpea algo
        if (Physics.Raycast(rayo, out hit))
        {
            // Comprobar si lo que golpeó es el objeto actualmente seleccionado
            return hit.collider.gameObject == objetoSeleccionado;
        }

        return false;
    }
    private void SostenerObjeto()
    {
        estaSosteniendo = true;

        // Ignorar colisión entre el jugador y el objeto sostenido
        Physics.IgnoreCollision(objetoSeleccionado.GetComponent<Collider>(), GetComponent<Collider>(), true);

        objetoSeleccionado.transform.SetParent(puntoSujecion); // Hacerlo hijo del punto de sujeción
        objetoSeleccionado.transform.localPosition = Vector3.zero; // Centrarlo en el punto
        objetoSeleccionado.GetComponent<Rigidbody>().isKinematic = true; // Desactivar física
    
  if (objetoSeleccionado.CompareTag("Interactivo"))
        {
            cestoController.AgarrarCesto();
        }

  // Comportamiento específico para la regadera
    WateringCanController regadera = objetoSeleccionado.GetComponent<WateringCanController>();
    if (regadera != null)
    {
        regadera.ActivarRegadera();
    }
}

    private void SoltarObjeto()
    {
        estaSosteniendo = false;

        if (objetoSeleccionado != null)
        {
            // Restaurar colisión entre el jugador y el objeto
            Physics.IgnoreCollision(objetoSeleccionado.GetComponent<Collider>(), GetComponent<Collider>(), false);

            objetoSeleccionado.transform.SetParent(null); // Quitar el objeto del punto de sujeción
            objetoSeleccionado.GetComponent<Rigidbody>().isKinematic = false; // Reactivar física
           
   if (objetoSeleccionado.CompareTag("Interactivo"))
            {
                cestoController.SoltarCesto();
            }
WateringCanController regadera = objetoSeleccionado.GetComponent<WateringCanController>();
        if (regadera != null)
        {
            regadera.DesactivarRegadera();
        }


 objetoSeleccionado = null;


        }


    }

    // Método para rotar el objeto basado en el giroscopio
    private void RotarObjetoConGiroscopio()
    {
        // Obtener la rotación del giroscopio
        Quaternion rotacionGiroscopio = Input.gyro.attitude;

        // Ajustar la rotación para que se alinee con el sistema de coordenadas de Unity
        Quaternion rotacionAjustada = new Quaternion(
            rotacionGiroscopio.x,
            rotacionGiroscopio.y,
            -rotacionGiroscopio.z,
            -rotacionGiroscopio.w
        );

        // Aplicar la rotación ajustada al objeto
        objetoSeleccionado.transform.localRotation = rotacionAjustada;
    }

  public void ActivarGiroscopio()
    {
        giroscopioActivo = true; // Activar el giroscopio
        Debug.Log("Giroscopio activado desde GyroscopeActivator");
if (cestoController != null)
        {
            cestoController.ActivarGiroscopio(); // Activar el giroscopio al presionar el botón
        }
 
    }

    public void DesactivarGiroscopio()
    {
        giroscopioActivo = false; // Desactivar el giroscopio
        Debug.Log("Giroscopio desactivado desde GyroscopeActivator");
if (cestoController != null)
        {
            cestoController.DesactivarGiroscopio(); // Desactivar el giroscopio al soltar el botón
        }


    }


}
