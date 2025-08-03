using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjetoMision : MonoBehaviour
{
    [SerializeField]
    private GameObject avisador;
    private float speedY = 0.2f;

    void Update()
    {
        //Subida y Bajada
        if (transform.position.y < 0.5f || transform.position.y > 1f)
        {
            speedY *= -1f;
        }
        transform.Translate(0, speedY * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        avisador.transform.Rotate(90, 0, 0);
        Destroy(gameObject);
    }
}
