using UnityEngine;
using UnityEngine.InputSystem;   // New Input System (L2_2)

// Handles the player's movement, jumping, aiming and shooting.
// Based on the professor's PlayerInputController (L2_2, L2_3, L2_4).
public class PlayerInputController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 6f;       // How fast the player walks
    [SerializeField] float jumpForce = 6f;   // How strong the jump is

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;  // The Bullet prefab to spawn
    [SerializeField] Transform firePoint;      // Where bullets come out
    [SerializeField] float fireCooldown = 0.25f; // Seconds between shots
    [SerializeField] LayerMask clickableLayers;  // Which layers the mouse ray can hit (Ground)

    private Rigidbody rb;
    private Vector2 move;            // WASD input
    private bool jump;               // SPACE pressed
    private int groundContacts = 0;  // Ground check counter
    private bool IsGrounded => groundContacts > 0;

    private Vector2 mousePos;        // Mouse position on the screen (2D)
    private Vector3 lookAtPos;       // Mouse position in the 3D world (on the ground)
    private bool isAttack;           // Left mouse button held down
    private float nextFireTime = 0f; // When we're allowed to shoot again

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (jump) Jump();
        Move();
        Aim();

        // Shoot while the button is held, but only every 'fireCooldown' seconds
        // (otherwise it would create a bullet EVERY frame = ~60 per second!)
        if (isAttack && Time.time >= nextFireTime)
        {
            Fire();
        }
    }

    // ---------- MOVEMENT ----------
    private void Move()
    {
        Vector3 direction = new Vector3(move.x, 0, move.y);
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    // ---------- JUMP ----------
    private void Jump()
    {
        jump = false;
        if (!IsGrounded) return;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    // ---------- AIMING (L2_4) ----------
    private void Aim()
    {
        UpdateMousePosInWorld();       // Find where the mouse points on the ground
        transform.LookAt(lookAtPos);   // Turn the player to face that point
    }

    private void UpdateMousePosInWorld()
    {
        // Shoot an invisible ray from the camera through the mouse cursor
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        // If the ray hits the ground, remember that point
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, clickableLayers))
        {
            // Use the hit's X and Z, but the PLAYER's own height (Y),
            // so the player turns left/right but never tilts up/down
            lookAtPos = new Vector3(hit.point.x, transform.position.y, hit.point.z);
        }
    }

    // ---------- SHOOTING (L2_4) ----------
    private void Fire()
    {
        nextFireTime = Time.time + fireCooldown;   // Start the cooldown

        // Create a copy of the bullet prefab at the fire point,
        // facing the same way as the player
        Instantiate(bulletPrefab, firePoint.position, transform.rotation);
    }

    // ---------- INPUT CALLBACKS (sent by Player Input) ----------
    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }

    public void OnAttack(InputValue value)
    {
        isAttack = value.isPressed;   // True when pressed, false when released
    }

    public void OnMouseMove(InputValue value)
    {
        mousePos = value.Get<Vector2>();   // Mouse position in screen pixels
    }

    // ---------- GROUND CHECK (L2_3) ----------
    private void OnTriggerEnter(Collider other)
    {
        groundContacts++;
    }

    private void OnTriggerExit(Collider other)
    {
        groundContacts = Mathf.Max(0, groundContacts - 1);
    }

    // ---------- DEBUG DRAWING (L2_4) ----------
    // Draws a line from the fire point to the mouse position in the Scene view
    // (only visible while developing, never in the final game)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        if (firePoint) Gizmos.DrawLine(firePoint.position, lookAtPos);
        Gizmos.DrawWireSphere(lookAtPos, 0.1f);
    }
}