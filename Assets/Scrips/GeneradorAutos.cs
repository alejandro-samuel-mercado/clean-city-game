using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorAutos : MonoBehaviour
{


    [SerializeField]
    private GameObject enemy02;
    [SerializeField]
    private float initTime;
    [SerializeField]
    private float repeatTime;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("GenerateCar", initTime, repeatTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GenerateCar()
    {
        Instantiate(enemy02, transform.position, transform.rotation);
    }
}
