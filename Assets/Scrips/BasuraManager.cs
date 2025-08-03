using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class BasuraManager : MonoBehaviour
{
    private Rigidbody rb; // Referencia al Rigidbody de la basura
    private bool estaLiberada = false; // Indica si la basura ya se soltó del cesto

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false; // Inicialmente desactivamos la física de la basura
    }

    // Método para liberar la basura y permitir que caiga
    public void LiberarBasura()
    {
        if (!estaLiberada)
        {
            estaLiberada = true;
            rb.isKinematic = false; // Activar la física para que la basura pueda caer
            transform.SetParent(null); // Deja de ser hija del cesto
            Debug.Log($"{gameObject.name} ha sido liberada.");
        }
    }
}

