using UnityEngine;
using UnityEngine.InputSystem;   // New Input System (L2_2)

// Handles the player's movement and jumping.
// PlayerInputController (L2_2 + L2_3).
public class PlayerInputController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 6f;      // How fast the player walks
    [SerializeField] float jumpForce = 6f;  // How strong the jump is

    private Rigidbody rb;            // Reference to the Rigidbody (physics)
    private Vector2 move;            // WASD input: x = A/D, y = W/S
    private bool jump;               // True when SPACE was pressed
    private int groundContacts = 0;  // How many "Ground" objects the feet trigger touches

    // We're grounded if the feet trigger touches at least one Ground object
    private bool IsGrounded => groundContacts > 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();   // GetComponent<X>() from L2_2
    }

    void Update()
    {
        if (jump) Jump();
        Move();
    }

    // ---------- MOVEMENT ----------
    private void Move()
    {
        // W/S move along Z (forward/back), A/D along X (left/right)
        Vector3 direction = new Vector3(move.x, 0, move.y);

        // Space.World: WASD always moves the same way on screen,
        // even after the player rotates to aim with the mouse
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    // ---------- JUMP ----------
    private void Jump()
    {
        jump = false;                 // Use up the jump input
        if (!IsGrounded) return;      // No jumping in the air (L2_3)

        // An instant push upwards on the Rigidbody
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    // ---------- INPUT CALLBACKS (sent by Player Input) ----------
    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();   // WASD as a 2D vector
    }

    public void OnJump(InputValue value)
    {
        jump = value.isPressed;        // SPACE pressed
    }

    // ---------- GROUND CHECK (L2_3) ----------
    // The feet trigger only "sees" the Ground layer (Exclude Layers)
    private void OnTriggerEnter(Collider other)
    {
        groundContacts++;
    }

    private void OnTriggerExit(Collider other)
    {
        groundContacts = Mathf.Max(0, groundContacts - 1);  // Never below 0
    }
}