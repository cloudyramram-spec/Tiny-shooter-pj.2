using UnityEngine;

// An invisible trigger under the level, the player dies by falling
public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Did the player fall in?
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player) player.Die();
    }
}