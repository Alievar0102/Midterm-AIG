using UnityEngine;

public class Duckling : MonoBehaviour
{
    public float speedIdle = 1.5f;
    public float speedPlay = 2f;
    public float speedAlert = 3f;
    public float speedFlee = 4f;

    [Header("Flee")]
    public float fleeDistance = 5f;
    public float fleeInterval = 0.3f;
    private float fleeTimer;
    public float minX, maxX, minZ, maxZ;

    [Header("Alert")]
    public float alertDistance = 3f;
    public float alertInterval = 0.3f;
    private float alertTimer;

    [Header("Idle")]
    public float wanderRadius = 3f;
    public float wanderPause = 2f;
    private float wanderTimer;
    private Vector3 homePosition;

    [Header("References")]
    private DucklingFSM fsm;
    private Sensor sensor;
    private DuckMovement movement;

    private DucklingFSM.State prevState;

    public Transform playPoints;
    public Transform exitPoints;

    private Transform prevPoint;

    private bool enteringPond = false;
    private bool leavingPond = false;

    public Transform fox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fsm = GetComponent<DucklingFSM>();
        sensor = GetComponent<Sensor>();
        movement = GetComponent<DuckMovement>();
        homePosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (fsm.currentState != prevState)
        {
            if (prevState == DucklingFSM.State.Play)
            {
                Transform destination = FindExitPoint();
                if (destination != null)
                {
                    movement.AllowAllAccess();
                    leavingPond = true;

                    movement.DuckMove(destination.position);
                }
            }

            prevState = fsm.currentState;

            if (fsm.currentState == DucklingFSM.State.Idle) movement.SetSpeed(speedIdle);
            if (fsm.currentState == DucklingFSM.State.Play) movement.SetSpeed(speedPlay);
            if (fsm.currentState == DucklingFSM.State.Alert) movement.SetSpeed(speedAlert);
            if (fsm.currentState == DucklingFSM.State.Flee) movement.SetSpeed(speedFlee);

            if (fsm.currentState == DucklingFSM.State.Idle)
            {
                prevPoint = null;
            }

            if (fsm.currentState == DucklingFSM.State.Play)
            {
                Transform destination = FindStartPoint();
                if (destination != null)
                {
                    movement.AllowAllAccess();
                    enteringPond = true;

                    movement.DuckMove(destination.position);
                }
            }

            if (fsm.currentState == DucklingFSM.State.Alert) alertTimer = 0f;
            if (fsm.currentState == DucklingFSM.State.Flee) fleeTimer = 0f;
        }

        if (enteringPond)
        {
            if (movement.IsDestinationReached())
            {
                movement.PondAccess(true);
                movement.DuckStop();
                enteringPond = false;
            }

            return;
        }

        if (leavingPond)
        {
            if (movement.IsDestinationReached())
            {
                movement.PondAccess(false);
                movement.DuckStop();
                leavingPond = false;
            }

            return;
        }

        if (fsm.currentState == DucklingFSM.State.Idle) Idle();
        if (fsm.currentState == DucklingFSM.State.Play) Play();
        if (fsm.currentState == DucklingFSM.State.Alert) Alert();
        if (fsm.currentState == DucklingFSM.State.Flee) Flee();
    }

    private void Idle()
    {
        if (!movement.IsDestinationReached()) return;

        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f)
        {
            if (movement.GetRandomPoint(homePosition, wanderRadius, out Vector3 point))
                movement.DuckMove(point);

            wanderTimer = wanderPause;
        }
    }

    private void Play()
    {
        if (movement.IsDestinationReached())
        {
            Transform destination = GetRandomPoint();

            if (destination != null) movement.DuckMove(destination.position);
        }
    }

    private void Alert()
    {
        alertTimer -= Time.deltaTime;

        if (alertTimer <= 0f)
        {
            Vector3 alertDirection = (transform.position - sensor.lastHeardPosition).normalized;
            Vector3 destination = transform.position + (alertDirection * alertDistance);

            movement.DuckMove(destination);

            alertTimer = alertInterval;
        }
    }

    private void Flee()
    {
        fleeTimer -= Time.deltaTime;

        if (fleeTimer <= 0f)
        {
            Vector3 fleeDirection = (transform.position - fox.position).normalized;
            Vector3 destination = transform.position + (fleeDirection * fleeDistance);

            destination.x = Mathf.Clamp(destination.x, minX, maxX);
            destination.z = Mathf.Clamp(destination.z, minZ, maxZ);

            movement.DuckMove(destination);

            fleeTimer = fleeInterval;
        }
    }

    private Transform FindStartPoint()
    {
        float shortestDistance = Mathf.Infinity;
        Transform destination = null;

        foreach (Transform point in playPoints)
        {
            if (point == null) continue;

            float distance = Vector3.Distance(transform.position, point.position);

            if (distance  < shortestDistance)
            {
                shortestDistance = distance;
                destination = point;
            }
        }

        return destination;
    }

    private Transform GetRandomPoint()
    {
        if (playPoints == null || playPoints.childCount == 0) return null;

        if (playPoints.childCount == 1)
        {
            prevPoint = playPoints.GetChild(0);
            return prevPoint;
        }

        Transform newPoint;

        do
        {
            int index = Random.Range(0, playPoints.childCount);
            newPoint = playPoints.GetChild(index);
        } while (newPoint == prevPoint);

        prevPoint = newPoint;

        return newPoint;
    }    

    private Transform FindExitPoint()
    {
        float farthestDistance = Mathf.NegativeInfinity;
        Transform destination = null;

        foreach (Transform point in exitPoints)
        {
            if (point == null) continue;

            float distance = Vector3.Distance(fox.position, point.position);

            if (distance > farthestDistance)
            {
                farthestDistance = distance;
                destination = point;
            }
        }

        return destination;
    }
}