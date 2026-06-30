using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ChaserAI : MonoBehaviour
{
    public Transform player;
    public float catchDistance = 1.5f;

    [Header("Endless Mode Settings")]
    public float followDistance = 5f;
    public float followSpeed = 10f;
    public Vector3 endlessOffset = new Vector3(0, 0, -5f);

    private NavMeshAgent agent;
    private bool isMazeMode;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (GameManager.Instance != null && GameManager.Instance.currentMode == GameManager.GameMode.Maze)
        {
            isMazeMode = true;
        }
        else
        {
            isMazeMode = false;
            // Disable agent in endless mode so we can move it manually
            agent.enabled = false;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            if (agent.enabled) agent.isStopped = true;
            return;
        }

        if (player == null) return;

        if (isMazeMode)
        {
            HandleMazeChase();
        }
        else
        {
            HandleEndlessFollow();
        }

        CheckCatchPlayer();
    }

    private void HandleMazeChase()
    {
        if (agent.enabled)
        {
            agent.SetDestination(player.position);
        }
    }

    private void HandleEndlessFollow()
    {
        // Simple follow logic: trail behind the player
        Vector3 targetPosition = player.position + endlessOffset;
        targetPosition.x = player.position.x; // Match lane
        
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);
        transform.LookAt(player);
    }

    private void CheckCatchPlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= catchDistance)
        {
            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            if (pm != null && pm.IsInvincible())
            {
                // Stun or ignore
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver(gameObject.name + " caught you!");
            }
        }
    }
}
