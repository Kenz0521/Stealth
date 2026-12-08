using UnityEngine;

public class GoalPoint : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        // Only the player can complete the level.
        if (other.CompareTag("Player"))
        {
            gameManager.WinGame();
        }
    }
}
