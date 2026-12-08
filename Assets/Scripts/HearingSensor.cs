using UnityEngine;

public class HearingSensor : MonoBehaviour
{
    [Header("Sensor Settings")]
    [SerializeField] private LayerMask obstacleLayer;

    private GuardAI guardAI;

    void Awake()
    {
        guardAI = GetComponentInParent<GuardAI>();
    }

    void OnTriggerStay(Collider other)
    {
        // Only detect the player.
        if (!other.CompareTag("Player"))
            return;

        PlayerMovement player =
            other.GetComponent<PlayerMovement>();

        if (player == null)
            return;

        // Sneaking and standing still are silent.
        if (player.IsSneaking || !player.IsMoving)
            return;

        // Check if a wall is blocking the sound.
        if (Physics.Linecast(
            transform.position,
            player.transform.position,
            obstacleLayer,
            QueryTriggerInteraction.Ignore))
        {
            return;
        }

        // Notify the guard of the sound.
        guardAI.HearSound(player.transform.position);
    }
}
