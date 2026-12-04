
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        playercontroller player = other.GetComponentInParent<playercontroller>();

        if (player != null)
        {
            player.spawnPoint = transform.position + Vector3.up * 1f;

            Debug.Log("Checkpoint activated! New spawn: " + player.spawnPoint);
        }
    }
}
