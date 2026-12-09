using System.Collections;
using UnityEngine;

public class MotherDuck : MonoBehaviour
{
    public float speedPatrol;
    public float speedInvestigate;
    public float speedChase;

    public float attackDamage;

    private MotherDuckFSM fsm;
    private Sensor sensor;
    private DuckMovement movement;

    private MotherDuckFSM.State prevState;

    public Transform[] patrolGroups;
    private Transform patrolPoints;

    private Transform prevPoint;

    public Transform fox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fsm = GetComponent<MotherDuckFSM>();
        sensor = GetComponent<Sensor>();
        movement = GetComponent<DuckMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (fsm.currentState != prevState)
        {
            prevState = fsm.currentState;

            if (fsm.currentState == MotherDuckFSM.State.Patrol)
            {
                movement.SetSpeed(speedPatrol);
                StartPatrol();
            }

            if (fsm.currentState == MotherDuckFSM.State.Investigate)
            {
                movement.SetSpeed(speedInvestigate);
                StartInvestigate();
            }

            if (fsm.currentState == MotherDuckFSM.State.Chase) movement.SetSpeed(speedChase);
        }

        if (fsm.currentState == MotherDuckFSM.State.Idle) Idle();
        if (fsm.currentState == MotherDuckFSM.State.Patrol) Patrol();
        if (fsm.currentState == MotherDuckFSM.State.Investigate) Investigate();
        if (fsm.currentState == MotherDuckFSM.State.Chase) Chase();
        if (fsm.currentState == MotherDuckFSM.State.Attack) Attack();
    }

    private void Idle()
    {
        movement.DuckStop();
    }

    private void StartPatrol()
    {
        FindPatrolGroup();
        prevPoint = null;

        if (patrolPoints != null && patrolPoints.childCount > 0)
        {
            Transform destination = GetRandomPoint();
            movement.DuckMove(destination.position);
        }
    }

    private void Patrol()
    {
        if (movement.IsDestinationReached())
        {
            Transform destination = GetRandomPoint();

            if (destination != null) movement.DuckMove(destination.position);
        }
    }

    private void StartInvestigate()
    {
        movement.DuckMove(sensor.lastHeardPosition);
    }

    private void Investigate()
    {
        if (movement.IsDestinationReached()) movement.DuckStop();
    }

    private void Chase()
    {
        movement.DuckMove(fox.position);
    }

    private void Attack()
    {

    }

    private void FindPatrolGroup()
    {
        patrolPoints = null;

        float shortestDistance = Mathf.Infinity;

        foreach (Transform group in patrolGroups)
        {
            if (group == null) continue;

            float distance = Vector3.Distance(transform.position, group.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                patrolPoints = group;
            }
        }
    }

    private Transform GetRandomPoint()
    {
        if (patrolPoints == null || patrolPoints.childCount == 0) return null;

        if (patrolPoints.childCount == 1)
        {
            prevPoint = patrolPoints.GetChild(0);
            return prevPoint;
        }

        Transform newPoint;

        do
        {
            int index = Random.Range(0, patrolPoints.childCount);
            newPoint = patrolPoints.GetChild(index);
        } while (newPoint == prevPoint);

        prevPoint = newPoint;

        return newPoint;
    }
}
