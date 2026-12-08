using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GuardAI : MonoBehaviour
{
    public enum GuardState
    {
        Patrol,
        Investigate,
        Pursue
    }

    [Header("Current State")]
    [SerializeField]
    private GuardState currentState =
        GuardState.Patrol;

    [Header("Patrol Settings")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolSpeed = 3f;
    [SerializeField] private float waypointDistance = 0.3f;

    [Header("Investigation Settings")]
    [SerializeField] private float investigationTime = 3f;
    [SerializeField] private float turnSpeed = 5f;

    [Header("Pursuit Settings")]
    [SerializeField] private float pursueSpeed = 6f;
    [SerializeField] private float catchDistance = 1.2f;
    [SerializeField] private float searchTravelTime = 8f;

    [Header("Sensors")]
    [SerializeField] private SightSensor sightSensor;

    private NavMeshAgent agent;
    private int currentPointIndex = 0;

    private Vector3 investigationPosition;
    private float investigationTimer;

    private Transform player;
    private Vector3 lastKnownPosition;

    private bool movingToLastKnownPosition;
    private float searchTravelTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (sightSensor == null)
        {
            sightSensor =
                GetComponentInChildren<SightSensor>();
        }
    }

    void Start()
    {
        StartPatrol();
    }

    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        // Run the current guard state.
        switch (currentState)
        {
            case GuardState.Patrol:
                Patrol();
                break;

            case GuardState.Investigate:
                Investigate();
                break;

            case GuardState.Pursue:
                Pursue();
                break;
        }
    }

    // ---------------- PATROL ----------------

    void StartPatrol()
    {
        currentState = GuardState.Patrol;

        agent.speed = patrolSpeed;
        agent.isStopped = false;
        agent.updateRotation = true;

        movingToLastKnownPosition = false;

        MoveToPatrolPoint();
    }

    void Patrol()
    {
        // Check whether the player is visible.
        if (sightSensor.CanSeePlayer(
            out Transform visiblePlayer))
        {
            investigationPosition =
                visiblePlayer.position;

            StartInvestigation();
            return;
        }

        if (patrolPoints.Length == 0)
            return;

        // Move to the next patrol point.
        if (!agent.pathPending &&
            agent.remainingDistance <= waypointDistance)
        {
            currentPointIndex++;

            if (currentPointIndex >= patrolPoints.Length)
            {
                currentPointIndex = 0;
            }

            MoveToPatrolPoint();
        }
    }

    void MoveToPatrolPoint()
    {
        if (patrolPoints.Length == 0)
            return;

        agent.SetDestination(
            patrolPoints[currentPointIndex].position
        );
    }

    // ---------------- HEARING ----------------

    public void HearSound(Vector3 soundPosition)
    {
        if (currentState != GuardState.Patrol)
            return;

        investigationPosition = soundPosition;

        StartInvestigation();

        Debug.Log("Guard heard the player!");
    }

    // ---------------- INVESTIGATE ----------------

    void StartInvestigation()
    {
        currentState = GuardState.Investigate;

        agent.isStopped = true;
        agent.updateRotation = false;

        movingToLastKnownPosition = false;
        investigationTimer = investigationTime;

        Debug.Log("Guard is investigating.");
    }

    void Investigate()
    {
        // Turn toward the detected sound or player.
        Vector3 direction =
            investigationPosition - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        // If the player becomes visible, pursue them.
        if (sightSensor.CanSeePlayer(
            out Transform visiblePlayer))
        {
            StartPursuit(visiblePlayer);
            return;
        }

        investigationTimer -= Time.deltaTime;

        // Return to patrol if nothing is found.
        if (investigationTimer <= 0f)
        {
            Debug.Log("Guard returned to patrol.");

            StartPatrol();
        }
    }

    // ---------------- PURSUE ----------------

    void StartPursuit(Transform detectedPlayer)
    {
        currentState = GuardState.Pursue;

        player = detectedPlayer;
        lastKnownPosition = player.position;

        agent.speed = pursueSpeed;
        agent.isStopped = false;
        agent.updateRotation = true;

        movingToLastKnownPosition = false;

        agent.SetDestination(lastKnownPosition);

        Debug.Log("Guard is pursuing the player!");
    }

    void Pursue()
    {
        // Continue chasing while the player is visible.
        if (sightSensor.CanSeePlayer(
            out Transform visiblePlayer))
        {
            player = visiblePlayer;

            lastKnownPosition = player.position;
            movingToLastKnownPosition = false;

            agent.SetDestination(lastKnownPosition);

            // Check whether the guard caught the player.
            Vector3 difference =
                player.position - transform.position;

            difference.y = 0f;

            if (difference.magnitude <= catchDistance)
            {
                CatchPlayer();
            }

            return;
        }

        // Player is no longer visible.
        if (!movingToLastKnownPosition)
        {
            movingToLastKnownPosition = true;
            searchTravelTimer = searchTravelTime;

            agent.SetDestination(lastKnownPosition);

            Debug.Log("Guard lost sight of the player.");
        }

        searchTravelTimer -= Time.deltaTime;

        // Investigate after reaching the last known
        // position, or if the destination is unreachable.
        if ((!agent.pathPending &&
            agent.remainingDistance <= waypointDistance)
            || searchTravelTimer <= 0f)
        {
            investigationPosition = lastKnownPosition;

            StartInvestigation();
        }
    }

    // ---------------- GAME OVER ----------------

    void CatchPlayer()
    {
        Debug.Log("Player caught! Restarting level.");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    // ---------------- GIZMOS ----------------

    void OnDrawGizmosSelected()
    {
        if (patrolPoints == null ||
            patrolPoints.Length == 0)
            return;

        Gizmos.color = Color.green;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[i] == null)
                continue;

            Gizmos.DrawSphere(
                patrolPoints[i].position, 0.2f
            );

            int nextPoint =
                (i + 1) % patrolPoints.Length;

            if (patrolPoints[nextPoint] != null)
            {
                Gizmos.DrawLine(
                    patrolPoints[i].position,
                    patrolPoints[nextPoint].position
                );
            }
        }
    }
}
