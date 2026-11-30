using UnityEngine;

// Keeps a World Space canvas (like a health bar) always facing the camera.
// From the professor's slides (L2_5).
public class CanvasRotationController : MonoBehaviour
{
    void Update()
    {
        // Copy the camera's rotation, so the canvas always "looks" at it
        transform.rotation = Camera.main.transform.rotation;
    }
}