
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class playercontroller : MonoBehaviour
{
    private Rigidbody player;
    private Animator animator;
    private Vector3 startingPosition;

    [Header("Movement & Camera")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float speed = 2.8f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float acceleration = 25f;
    [SerializeField] private float deceleration = 18f;

    [Header("Jumping & Gravity")]
    [SerializeField] private float jumpForce = 6.65f;
    [SerializeField] public float gravityScale = 2.0f;

    [Header("Diving")]
    [SerializeField] public float diveForce = 10f;
    [SerializeField] public float diveGravityMod = 1.5f;
    [SerializeField] public float divePop = 6f;
    [Range(0f, 1f)]
    [SerializeField] private float diveLandKeepMomentum = 0.35f;

    [Header("Knockback")]
    [SerializeField] private float knockbackLandDeceleration = 45f;

    [Header("Respawn System")]
    [SerializeField] public Vector3 spawnPoint;

    private float knockbackTimer;
    private bool isGrounded;
    private float groundCushionTime = 0.05f;
    private float lastGroundedTime;
    private float lastJumpTime;
    private Vector3 moveDirection;

    private bool canDive = false;
    public bool isDiving = false;


    void Start()
    {
        startingPosition = transform.position;
        player = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        player.useGravity = false;
        player.freezeRotation = true;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        spawnPoint = transform.position;
    }

    void Update()
    {
        if (isGrounded && Time.time - lastJumpTime > 0.15f)
        {
            lastGroundedTime = Time.time;
        }

        bool canJump = isGrounded ||(Time.time - lastGroundedTime <= groundCushionTime);

        // Jump & Dive Input
        if (Input.GetButtonDown("Jump"))
        {
            if (canJump)
            {
                player.linearVelocity = new Vector3(
                    player.linearVelocity.x,
                    0f,
                    player.linearVelocity.z
                );

                player.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

                isGrounded = false;
                lastGroundedTime = -1f;
                lastJumpTime = Time.time;

                canDive = true;

                if (animator != null)
                {
                    animator.SetTrigger("Jump");
                }
            }
            else if (canDive)
            {
                ExecuteDive();
            }
        }

        // Movement Input
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        moveDirection = Vector3.ClampMagnitude(
            camForward * z + camRight * x,
            1f
        );

        // Player Rotation
        if (moveDirection.sqrMagnitude > 0.01f && !isDiving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Animator Parameters
        if (animator != null)
        {
            animator.SetFloat("Speed", moveDirection.magnitude);
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsDiving", isDiving);
        }
    }

    void FixedUpdate()
    {
        // Custom Gravity
        Vector3 gravity = Physics.gravity * gravityScale;

        if (isDiving)
        {
            gravity *= diveGravityMod;
        }

        player.AddForce(gravity, ForceMode.Acceleration);

        // Knockback Timer
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        // Horizontal Movement
        if (!isDiving)
        {
            Vector3 targetVelocity = moveDirection * speed;

            Vector3 currentHorizontal = new Vector3(
                player.linearVelocity.x,
                0f,
                player.linearVelocity.z
            );

            float rate;

            // Faster deceleration when landing after knockback
            if (isGrounded && moveDirection.sqrMagnitude <= 0.01f)
            {
                rate = knockbackLandDeceleration;
            }
            else if (moveDirection.sqrMagnitude > 0.01f)
            {
                rate = acceleration;
            }
            else
            {
                rate = deceleration;
            }

            Vector3 smoothedHorizontal = Vector3.MoveTowards(
                currentHorizontal,
                targetVelocity,
                rate * Time.fixedDeltaTime
            );

            player.linearVelocity = new Vector3(
                smoothedHorizontal.x,
                player.linearVelocity.y,
                smoothedHorizontal.z
            );
        }
    }

    void OnCollisionStay(Collision collision)
    {
        // Prevent immediately registering as grounded after jumping
        if (Time.time - lastJumpTime <= 0.15f)
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.7f)
            {
                isGrounded = true;
                lastGroundedTime = Time.time;
                canDive = false;

                if (isDiving)
                {
                    player.linearVelocity = new Vector3(
                        player.linearVelocity.x * diveLandKeepMomentum,
                        player.linearVelocity.y,
                        player.linearVelocity.z * diveLandKeepMomentum
                    );

                    isDiving = false;
                }

                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (Time.time - lastJumpTime > 0.15f)
        {
            isGrounded = false;
            canDive = true;
        }
    }

    public void Launch(Vector3 velocity, float duration)
    {
        knockbackTimer = duration;

        player.linearVelocity = velocity;

        isGrounded = false;
        isDiving = false;

        lastJumpTime = Time.time;
    }

    void ExecuteDive()
    {
        player.linearVelocity = Vector3.zero;

        Vector3 diveDirection =
            (transform.forward * diveForce) +
            (Vector3.up * divePop);

        player.AddForce(diveDirection, ForceMode.Impulse);

        canDive = false;
        isDiving = true;

        if (animator != null)
        {
            animator.SetTrigger("Dive");
        }
    }

    public void Respawn()
    {
        // Stop all movement
        player.linearVelocity = Vector3.zero;
        player.angularVelocity = Vector3.zero;

        // Reset movement states
        isDiving = false;
        canDive = false;
        knockbackTimer = 0f;
        isGrounded = false;

        // Respawn
        transform.position = spawnPoint;
    }
    public void ResetToStart()
    {
        player.linearVelocity = Vector3.zero;
        player.angularVelocity = Vector3.zero;

        transform.position = startingPosition;

        isGrounded = false;
        isDiving = false;
        canDive = true;

        lastJumpTime = Time.time;
    }
    public bool HasMoved()
    {
        return new Vector3(
            player.linearVelocity.x,
            0f,
            player.linearVelocity.z
        ).magnitude > 0.1f;
    }
}
