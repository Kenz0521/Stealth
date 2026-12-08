using UnityEngine;

public class SightSensor : MonoBehaviour
{
    [Header("Vision Settings")]
    [SerializeField] private float fieldOfView = 90f;
    [SerializeField] private LayerMask obstacleLayer;

    private GuardAI guardAI;
    private SphereCollider sightCollider;
    private Transform playerInRange;

    void Awake()
    {
        guardAI = GetComponentInParent<GuardAI>();
        sightCollider = GetComponent<SphereCollider>();
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = other.transform;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = null;
        }
    }

    public bool CanSeePlayer(out Transform player)
    {
        player = playerInRange;

        if (player == null)
            return false;

        // Direction from the guard to the player.
        Vector3 directionToPlayer =
            player.position - transform.position;

        // Make sure the player is within range.
        if (directionToPlayer.magnitude >
            sightCollider.radius)
        {
            return false;
        }

        // Flatten the direction for horizontal vision.
        directionToPlayer.y = 0f;
        directionToPlayer.Normalize();

        // Calculate the dot product.
        float dot = Vector3.Dot(
            guardAI.transform.forward,
            directionToPlayer
        );

        // Calculate the minimum dot product
        // required for the field of view.
        float minimumDot = Mathf.Cos(
            fieldOfView * 0.5f * Mathf.Deg2Rad
        );

        // Player is outside the field of view.
        if (dot < minimumDot)
            return false;

        // Check if a wall blocks the player.
        if (Physics.Linecast(
            transform.position,
            player.position,
            obstacleLayer,
            QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        return true;
    }

    // Draw the guard's field of view.
    void OnDrawGizmosSelected()
    {
        SphereCollider sensor =
            GetComponent<SphereCollider>();

        if (sensor == null)
            return;

        Gizmos.color = Color.yellow;

        Vector3 leftDirection =
            Quaternion.Euler(0, -fieldOfView / 2f, 0)
            * transform.forward;

        Vector3 rightDirection =
            Quaternion.Euler(0, fieldOfView / 2f, 0)
            * transform.forward;

        Gizmos.DrawRay(
            transform.position,
            leftDirection * sensor.radius
        );

        Gizmos.DrawRay(
            transform.position,
            rightDirection * sensor.radius
        );

        Gizmos.DrawWireSphere(
            transform.position,
            sensor.radius
        );
    }
}
