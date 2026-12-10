using UnityEngine;
using UnityEngine.AI;

public class Test : MonoBehaviour
{
    public Transform destination;
    private NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.areaMask = NavMesh.AllAreas;
    }

    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(destination.position);
    }
}
