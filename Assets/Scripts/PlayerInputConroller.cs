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
    [SerializeField] GameObject bulletPrefab;    // The Bullet prefab to spawn
    [SerializeField] Transform firePoint;        // Where bullets come out
    [SerializeField] float fireCooldown = 0.25f; // Seconds between shots

    private Rigidbody rb;
    private Vector2 move;            // WASD input
    private bool jump;               // SPACE pressed
    private int groundContacts = 0;  // Ground check counter
    private bool IsGrounded => groundContacts > 0;

    private Vector2 mousePos;        // Mouse position on the screen (2D)
    private Vector3 aimPoint;        // Where the mouse points in the 3D world, at gun height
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

    // ---------- AIMING (based on L2_4) ----------
    private void Aim()
    {
        UpdateMousePosInWorld();

        // Turn the body towards the aim point, but only left/right (no tilting)
        Vector3 lookPos = new Vector3(aimPoint.x, transform.position.y, aimPoint.z);
        transform.LookAt(lookPos);
    }

    private void UpdateMousePosInWorld()
    {
        // A ray from the camera through the mouse cursor (same as L2_4)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        // Instead of hitting the ground, the ray hits an invisible flat plane
        // at the height of the gun (the fire point).
        // -> The aim point is always at bullet height, even when the cursor
        //    is over an enemy, a platform or a gap.
        Plane gunPlane = new Plane(Vector3.up, firePoint.position);

        if (gunPlane.Raycast(ray, out float distance))
        {
            aimPoint = ray.GetPoint(distance);   // The exact 3D point under the cursor
        }
    }

    // ---------- SHOOTING (L2_4) ----------
    private void Fire()
    {
        nextFireTime = Time.time + fireCooldown;   // Start the cooldown

        // Create the bullet at the fire point...
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // ...and point it straight at the aim point (like the professor's LookAt in L2_4)
        bullet.transform.LookAt(aimPoint);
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
        isAttack = value.isPressed;
    }

    public void OnMouseMove(InputValue value)
    {
        mousePos = value.Get<Vector2>();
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
    // Draws the aim line in the Scene view (only while developing)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        if (firePoint) Gizmos.DrawLine(firePoint.position, aimPoint);
        Gizmos.DrawWireSphere(aimPoint, 0.1f);
    }
}