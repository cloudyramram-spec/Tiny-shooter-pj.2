using UnityEngine;

// keeps a  canvas (for the health bar) always facing the camera.

public class CanvasRotationController : MonoBehaviour
{
    void Update()
    {
        // Copy the camera's rotation, so the canvas always "looks" at it
        transform.rotation = Camera.main.transform.rotation;
    }
}