using UnityEngine;
using UnityEngine.AI;

public class DuckMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    private Vector3 prevDestination;
    private bool hasDestination = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void SetSpeed(float speed)
    {
        if (agent == null || !agent.isOnNavMesh) return;

        agent.speed = speed;
    }

    public void DuckMove(Vector3 destination)
    {
        if (agent == null || !agent.isOnNavMesh) return;

        agent.isStopped = false;

        if (!hasDestination || destination != prevDestination)
        {
            agent.SetDestination(destination);

            prevDestination = destination;
            hasDestination = true;
        }
    }

    public void DuckStop()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        agent.isStopped = true;
        hasDestination = false;
    }

    public bool IsDestinationReached()
    {
        if (agent == null || !agent.isOnNavMesh) return false;

        return !agent.pathPending && agent.hasPath
            && agent.remainingDistance <= agent.stoppingDistance;
    }
}
