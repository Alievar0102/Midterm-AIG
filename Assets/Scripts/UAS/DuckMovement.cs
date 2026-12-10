using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DuckMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void SetSpeed(float speed)
    {
        if (agent == null || speed <= 0f) return;
        agent.speed = speed;
    }

    public void DuckMove(Vector3 destination)
    {
        if (agent == null || !agent.isOnNavMesh) return;

        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void DuckStop()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero;
    }

    public bool IsDestinationReached()
    {
        if (agent == null || !agent.isOnNavMesh) return false;
        if (agent.pathPending) return false;
        if (!agent.hasPath) return true;
        return agent.remainingDistance <= agent.stoppingDistance;
    }

    public void FaceTarget(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, 10f * Time.deltaTime);
    }

    public bool GetRandomPoint(Vector3 center, float range, out Vector3 result)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 randomPoint = center + Random.insideUnitSphere * range;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 1f, agent != null ? agent.areaMask : NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = center;
        return false;
    }

    public void PondAccess(bool canEnterPond)
    {
        if (agent == null) return;

        if (canEnterPond)
            agent.areaMask = 1 << NavMesh.GetAreaFromName("Pond");
        else
            agent.areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
    }

    public void AllowAllAccess()
    {
        if (agent == null) return;

        agent.areaMask =
            (1 << NavMesh.GetAreaFromName("Pond")) |
            (1 << NavMesh.GetAreaFromName("Walkable"));
    }
}