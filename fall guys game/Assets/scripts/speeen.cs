using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SpinObject : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 120f, 0f);

    [Header("Spin Launch Settings")]
    [SerializeField] private float horizontalForce = 4f; // Force per meter from the center pivot
    [SerializeField] private float minHorizontalForce = 3f; // Minimum push near the center
    [SerializeField] private float upwardPop = 4f;
    [SerializeField] private float stunDuration = 0.25f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void FixedUpdate()
    {
        Quaternion delta = Quaternion.Euler(rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(rb.rotation * delta);
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody hitRb = collision.rigidbody;
        if (hitRb != null && !hitRb.isKinematic)
        {
            // Vector and horizontal distance (radius) from the beam's center to the player
            Vector3 fromCenter = collision.transform.position - transform.position;
            fromCenter.y = 0f;
            float distanceFromCenter = fromCenter.magnitude;

            // Convert rotation speed to world space and find tangential sweep direction
            Vector3 worldSpinAxis = transform.TransformDirection(rotationSpeed);
            Vector3 sweepDir = Vector3.Cross(worldSpinAxis, fromCenter);
            sweepDir.y = 0f;

            // Fallback if hit dead-center on the pivot
            if (sweepDir.sqrMagnitude < 0.001f)
            {
                sweepDir = collision.transform.position - collision.GetContact(0).point;
                sweepDir.y = 0f;
            }
            sweepDir.Normalize();

            // Scale launch strength by distance from the center pivot
            float scaledForce = Mathf.Max(minHorizontalForce, distanceFromCenter * horizontalForce);
            Vector3 launchVelocity = (sweepDir * scaledForce) + (Vector3.up * upwardPop);

            playercontroller pc = collision.gameObject.GetComponent<playercontroller>();
            if (pc != null)
            {
                pc.Launch(launchVelocity, stunDuration);
            }
            else
            {
                hitRb.linearVelocity = launchVelocity;
            }
        }
    }
}
