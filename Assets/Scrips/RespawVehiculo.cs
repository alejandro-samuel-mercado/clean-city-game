using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawVehiculo : MonoBehaviour
{
    [SerializeField]
    private GameObject vehiculePlayer;
    [SerializeField]
    private Transform spawnpoint;


    void Update()
    {
        if (Input.GetButtonDown("Fire3")) //v
        {
            Respawn();
        }
    }

    void Respawn()
    {
        vehiculePlayer.transform.position = spawnpoint.position;
        vehiculePlayer.transform.rotation = spawnpoint.rotation;
    }
}
