using UnityEngine;

public class GyroscopeActivator : MonoBehaviour
{
    public ObjectInteraction playerScript; // Referencia al script del jugador

    public void ActivarGiroscopio()
    {
        playerScript.ActivarGiroscopio();
    }

    public void DesactivarGiroscopio()
    {
        playerScript.DesactivarGiroscopio();
    }
}

