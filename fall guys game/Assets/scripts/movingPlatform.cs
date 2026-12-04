
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    public enum MovementMode { Loop, PingPong, OneWay }

    [Header("Path & Gizmos")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private Color gizmoColor = Color.cyan;

    [Header("Movement Settings")]
    [SerializeField] private MovementMode mode = MovementMode.PingPong;
    [SerializeField] private float speed = 3f;
    [SerializeField] private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Timing & Triggers")]
    [SerializeField] private float waitTimeAtWaypoint = 0.5f;
    [SerializeField] private bool startOnlyWhenPlayerStepsOn = false;

    private Rigidbody rb;

    private int currentIndex = 0;
    private int direction = 1;
    private bool isWaiting = false;
    private bool isActivated = false;
    private Vector3 movementDirection;

    private Vector3 segmentStartPos;
    private float segmentLength;
    private float segmentProgress;
    [Header("Wall Settings")]
    [SerializeField] private bool launchPlayerOnCollision = false;
    [SerializeField] private float launchForce = 12f;
    [SerializeField] private float upwardForce = 4f;
    [SerializeField] private float knockbackDuration = 0.4f;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody missing on: " + gameObject.name);
            return;
        }

        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void Start()
    {
        Debug.Log("Moving platform started: " + gameObject.name);

        if (rb == null)
        {
            Debug.LogError("Rigidbody is NULL on: " + gameObject.name);
            return;
        }

        if (waypoints == null || waypoints.Length < 2)
        {
            Debug.LogError("Waypoints missing on: " + gameObject.name);
            return;
        }

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
            {
                Debug.LogError("Waypoint " + i + " is NULL on: " + gameObject.name);
                return;
            }
        }
        Debug.Log("Object: " + gameObject.name);


        rb.position = waypoints[0].position;

        isActivated = !startOnlyWhenPlayerStepsOn;

        SetupNextSegment();
    }

    private void FixedUpdate()
    {
        Debug.Log("MovingPlatform FixedUpdate running: " + gameObject.name);
        if (!isActivated || isWaiting || waypoints == null || waypoints.Length < 2)
            return;

        segmentProgress += (speed * Time.fixedDeltaTime) / segmentLength;

        float evaluatedProgress = easeCurve.Evaluate(
            Mathf.Clamp01(segmentProgress)
        );

        Vector3 targetPosition = Vector3.Lerp(
            segmentStartPos,
            waypoints[currentIndex].position,
            evaluatedProgress
        );

        movementDirection = (targetPosition - rb.position).normalized;
        rb.MovePosition(targetPosition);

        if (segmentProgress >= 1f)
        {
            rb.MovePosition(waypoints[currentIndex].position);
            StartCoroutine(WaitAndAdvance());
        }
    }

    private IEnumerator WaitAndAdvance()
    {
        isWaiting = true;
        movementDirection = Vector3.zero;

        if (waitTimeAtWaypoint > 0f)
        {
            yield return new WaitForSeconds(waitTimeAtWaypoint);
        }

        AdvanceWaypointIndex();
        SetupNextSegment();

        isWaiting = false;
    }

    private void SetupNextSegment()
    {
        segmentStartPos = rb.position;

        segmentLength = Mathf.Max(
            0.001f,
            Vector3.Distance(segmentStartPos, waypoints[currentIndex].position)
        );

        segmentProgress = 0f;
    }

    private void AdvanceWaypointIndex()
    {
        if (mode == MovementMode.Loop)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
        }
        else if (mode == MovementMode.PingPong)
        {
            if (currentIndex + direction >= waypoints.Length ||
                currentIndex + direction < 0)
            {
                direction *= -1;
            }

            currentIndex += direction;
        }
        else if (mode == MovementMode.OneWay)
        {
            if (currentIndex < waypoints.Length - 1)
            {
                currentIndex++;
            }
            else
            {
                isActivated = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (startOnlyWhenPlayerStepsOn)
                isActivated = true;
        }
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        Gizmos.color = gizmoColor;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;

            Gizmos.DrawWireSphere(waypoints[i].position, 0.25f);

            if (i + 1 < waypoints.Length && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }
            else if (mode == MovementMode.Loop && waypoints[0] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[0].position
                );
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!launchPlayerOnCollision)
            return;

        playercontroller player = collision.gameObject.GetComponentInParent<playercontroller>();

        if (player != null)
        {
            Vector3 launchVelocity =
                movementDirection * launchForce +
                Vector3.up * upwardForce;

            player.Launch(launchVelocity, knockbackDuration);
        }
    }
}
