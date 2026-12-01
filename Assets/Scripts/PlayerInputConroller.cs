// PlayerInputController

using UnityEngine;
using UnityEngine.InputSystem;   

// Handles the player's movement, jumping, aiming and shooting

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

    private Vector2 mousePos;        // Mouse position on the screen 
    private Vector3 aimPoint;        // Where the mouse points in the 3D world, gun height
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



    // MOVEMENT
    private void Move()
    {
        Vector3 direction = new Vector3(move.x, 0, move.y); 
        //only moving on the ground, z is 0, since jump goes up
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
         //keeps the speed 
         //w means ^"up" not towards the mouse and so on
    }



    // JUMP 
    private void Jump()
    {
        jump = false;
        if (!IsGrounded) return; //no jumping unless touching the ground
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); //instant push, gravity brings the player down
    }



    // AIMING 
    private void Aim()
    {
        UpdateMousePosInWorld();

        // Turn the body towards the aim point
        Vector3 lookPos = new Vector3(aimPoint.x, transform.position.y, aimPoint.z);
        transform.LookAt(lookPos); //turns only left ans right, doesn't tilt
    }

    private void UpdateMousePosInWorld()
    {
        // A ray from the camera through the mouse cursor 
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        /* Instead of hitting the ground, the ray hits an invisible flat lane
         at the height of the gun ->*/
        Plane gunPlane = new Plane(Vector3.up, firePoint.position);

        if (gunPlane.Raycast(ray, out float distance))
        {
            aimPoint = ray.GetPoint(distance);   // The exact 3D point under the cursor
        }
    }



    // SHOOTING 
    private void Fire()
    {
        nextFireTime = Time.time + fireCooldown;   // Start the cooldown

        // Create the bullet at the fire point
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // and point it straight at the aim point 
        bullet.transform.LookAt(aimPoint);
    }



    // INPUT CALLBACKS (sent by Player Input)
    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>(); //reads WASD, called when they key are pressed
    }

    public void OnJump(InputValue value)
    {
        jump = value.isPressed; //when SPACE is pressed
    }

    public void OnAttack(InputValue value)
    {
        isAttack = value.isPressed;  //press to shoot release to stop
    }

    public void OnMouseMove(InputValue value)
    {
        mousePos = value.Get<Vector2>(); //the mouse screen position
    }



    // GROUND CHECK 
    private void OnTriggerEnter(Collider other)
    {
        groundContacts++;
    }

    private void OnTriggerExit(Collider other)
    {
        groundContacts = Mathf.Max(0, groundContacts - 1);
    }



    //  DEBUG DRAWING 
    // Draws the aim line in the Scene view
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        if (firePoint) Gizmos.DrawLine(firePoint.position, aimPoint);
        Gizmos.DrawWireSphere(aimPoint, 0.1f);
    }
}