using UnityEngine;

public class KillZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Looks directly for your integrated playercontroller script
        playercontroller player = other.GetComponent<playercontroller>();

        if (player != null)
        {
            player.Respawn();
        }
    }
}
