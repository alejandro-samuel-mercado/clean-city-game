using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class GyroManager : MonoBehaviour
{
    void Start()
    {
        // Activar el giroscopio
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
        else
        {
            Debug.LogWarning("El dispositivo no soporta giroscopio.");
        }
    }
}
