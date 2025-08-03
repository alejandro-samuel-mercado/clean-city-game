using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AI;

public class NPCMovimientoAleatorio : MonoBehaviour
{
    public float radioMovimiento = 10f; // Radio de movimiento aleatorio
    public float tiempoEntreMovimientos = 3f; // Tiempo entre movimientos

    private NavMeshAgent agente; // Componente NavMeshAgent

    private void Start()
    {
        // Obtener el componente NavMeshAgent
        agente = GetComponent<NavMeshAgent>();
        if (agente == null)
        {
            Debug.LogError("El objeto no tiene un componente NavMeshAgent.");
            return;
        }

        // Iniciar el ciclo de movimiento aleatorio
        StartCoroutine(MoverAleatoriamente());
    }

    private IEnumerator MoverAleatoriamente()
    {
        while (true)
        {
            // Esperar el tiempo definido antes de buscar una nueva posición
            yield return new WaitForSeconds(tiempoEntreMovimientos);

            // Generar una nueva posición aleatoria
            Vector3 nuevaPosicion = GenerarPosicionAleatoria();

            // Verificar si la posición es válida en el NavMesh
            if (NavMesh.SamplePosition(nuevaPosicion, out NavMeshHit hit, radioMovimiento, NavMesh.AllAreas))
            {
                // Mover al NPC a la posición encontrada
                agente.SetDestination(hit.position);
            }
        }
    }

    private Vector3 GenerarPosicionAleatoria()
    {
        // Generar un punto aleatorio dentro de una esfera 2D en el plano XZ
        Vector3 puntoAleatorio = Random.insideUnitSphere * radioMovimiento;
        puntoAleatorio.y = 0; // Mantener la altura constante

        // Obtener la posición global en relación con el NPC
        return transform.position + puntoAleatorio;
    }
}

