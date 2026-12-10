using UnityEngine;

[RequireComponent(typeof(DuckMovement))]
public class MotherDuckFSM : MonoBehaviour
{
    public enum State
    {
        Idle, Patrol, Investigate, Chase, Attack
    }

    public State currentState;

    [Header("References")]
    private Sensor sensor;
    public Transform fox;
    private DuckMovement movement;
    private MotherDuck stats;

    [Header("Idle (wander)")]
    public float minIdlePatrol = 5f;
    public float maxIdlePatrol = 10f;
    public float wanderRadius = 5f;
    public float wanderPause = 2f;
    private float timerIdlePatrol;
    private float timerWanderPause;
    private Vector3 homePosition;

    [Header("Patrol")]
    public Transform[] patrolGroups;
    public Transform[] waypoints;
    private int waypointIndex;
    private Transform currentGroup;
    private Transform prevPoint;

    [Header("Investigate")]
    public float searchDuration = 3f;
    public float searchTurnSpeed = 90f;
    private Vector3 investigateTarget;
    private Vector3 lastKnownFoxPosition;
    private float timerSearch;
    private bool isSearching;

    [Header("Chase")]
    public float chaseUpdateInterval = 0.2f;
    private float timerChase;

    [Header("Attack")]
    public float radiusAttack = 1.5f;
    public float attackExitBuffer = 0.5f;
    public float attackWindup = 0.4f;
    private float timerAttack;
    private Health foxHealth;
    private FoxController foxController;

    void Start()
    {
        movement = GetComponent<DuckMovement>();
        if (sensor == null) sensor = GetComponent<Sensor>();
        stats = GetComponent<MotherDuck>();
        homePosition = transform.position;

        foxHealth = fox.GetComponent<Health>();
        foxController = fox.GetComponent<FoxController>();

        currentState = State.Idle;
        EnterState(State.Idle);
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Idle: CheckIdle(); break;
            case State.Patrol: CheckPatrol(); break;
            case State.Investigate: CheckInvestigate(); break;
            case State.Chase: CheckChase(); break;
            case State.Attack: CheckAttack(); break;
        }

        switch (currentState)
        {
            case State.Idle: UpdateIdle(); break;
            case State.Patrol: UpdatePatrol(); break;
            case State.Investigate: UpdateInvestigate(); break;
            case State.Chase: UpdateChase(); break;
            case State.Attack: UpdateAttack(); break;
        }
    }

    private void CheckIdle()
    {
        if (sensor.isFoxSeen) ChangeState(State.Chase);
        else if (sensor.isFoxHeard) StartInvestigate(sensor.lastHeardPosition);
        else
        {
            timerIdlePatrol -= Time.deltaTime;
            if (timerIdlePatrol <= 0f)
            {
                if (HasPatrolRoute()) ChangeState(State.Patrol);
                else SetRandomTimer();
            }
        }
    }

    private void CheckPatrol()
    {
        if (sensor.isFoxSeen) ChangeState(State.Chase);
        else if (sensor.isFoxHeard) StartInvestigate(sensor.lastHeardPosition);
        else
        {
            timerIdlePatrol -= Time.deltaTime;
            if (timerIdlePatrol <= 0f) ChangeState(State.Idle);
        }
    }

    private void CheckInvestigate()
    {
        if (sensor.isFoxSeen) ChangeState(State.Chase);
        else if (isSearching && timerSearch <= 0f)
        {
            sensor.ClearSound();
            ChangeState(State.Idle);
        }
    }

    private void CheckChase()
    {
        if (!sensor.isFoxSeen) StartInvestigate(lastKnownFoxPosition);
        else if (DistanceToFox() <= radiusAttack) ChangeState(State.Attack);
    }

    private void CheckAttack()
    {
        if (!sensor.isFoxSeen) StartInvestigate(lastKnownFoxPosition);
        else if (DistanceToFox() > radiusAttack + attackExitBuffer) ChangeState(State.Chase);
    }

    private void UpdateIdle()
    {
        if (!movement.IsDestinationReached()) return;

        timerWanderPause -= Time.deltaTime;
        if (timerWanderPause <= 0f)
        {
            if (movement.GetRandomPoint(homePosition, wanderRadius, out Vector3 point))
                movement.DuckMove(point);

            timerWanderPause = wanderPause;
        }
    }

    private void UpdatePatrol()
    {
        if (movement.IsDestinationReached()) MoveToNextPatrolPoint();
    }

    private void UpdateInvestigate()
    {
        if (sensor.isFoxHeard && sensor.lastHeardPosition != investigateTarget)
        {
            investigateTarget = sensor.lastHeardPosition;
            isSearching = false;
            movement.DuckMove(investigateTarget);
            return;
        }

        if (!isSearching && movement.IsDestinationReached())
        {
            isSearching = true;
            timerSearch = searchDuration;
            movement.DuckStop();
        }

        if (isSearching)
        {
            timerSearch -= Time.deltaTime;
            transform.Rotate(0f, searchTurnSpeed * Time.deltaTime, 0f);
        }
    }

    private void UpdateChase()
    {
        lastKnownFoxPosition = fox.position;

        timerChase -= Time.deltaTime;
        if (timerChase <= 0f)
        {
            timerChase = chaseUpdateInterval;
            movement.DuckMove(fox.position);
        }
    }

    private void UpdateAttack()
    {
        lastKnownFoxPosition = fox.position;
        movement.FaceTarget(fox.position);

        timerAttack -= Time.deltaTime;
        if (timerAttack <= 0f)
        {
            timerAttack = stats != null ? stats.attackCooldown : 1.5f;
            RamFox();
        }
    }

    private void RamFox()
    {
        float damage = stats != null ? stats.attackDamage : 25f;
        float force = stats != null ? stats.knockbackForce : 8f;
        float stun = stats != null ? stats.stunDuration : 0.4f;

        if (foxHealth != null) foxHealth.TakeDamage(damage);
        if (foxController != null) foxController.Knockback(fox.position - transform.position, force, stun);
    }

    private void ChangeState(State newState)
    {
        if (currentState == newState) return;

        currentState = newState;
        EnterState(newState);
    }

    private void EnterState(State state)
    {
        switch (state)
        {
            case State.Idle:
                SetSpeed(stats != null ? stats.speedIdle : 0f);
                SetRandomTimer();
                timerWanderPause = wanderPause;
                movement.DuckStop();
                break;

            case State.Patrol:
                SetSpeed(stats != null ? stats.speedPatrol : 0f);
                SetRandomTimer();
                StartPatrol();
                break;

            case State.Investigate:
                SetSpeed(stats != null ? stats.speedInvestigate : 0f);
                isSearching = false;
                movement.DuckMove(investigateTarget);
                break;

            case State.Chase:
                SetSpeed(stats != null ? stats.speedChase : 0f);
                timerChase = 0f;
                break;

            case State.Attack:
                movement.DuckStop();
                timerAttack = attackWindup;
                break;
        }
    }

    private void StartInvestigate(Vector3 target)
    {
        investigateTarget = target;

        if (currentState == State.Investigate)
        {
            isSearching = false;
            movement.DuckMove(target);
        }
        else ChangeState(State.Investigate);
    }

    private void SetRandomTimer()
    {
        timerIdlePatrol = Random.Range(minIdlePatrol, maxIdlePatrol);
    }

    private void SetSpeed(float speed)
    {
        movement.SetSpeed(speed);
    }

    private float DistanceToFox()
    {
        return Vector3.Distance(transform.position, fox.position);
    }

    private bool HasPatrolRoute()
    {
        if (patrolGroups != null)
        {
            foreach (Transform group in patrolGroups)
            {
                if (group != null && group.childCount > 0) return true;
            }
        }

        return waypoints != null && waypoints.Length > 0;
    }

    private void StartPatrol()
    {
        currentGroup = FindNearestPatrolGroup();
        prevPoint = null;

        if (currentGroup != null) MoveToNextPatrolPoint();
        else
        {
            waypointIndex = GetNearestWaypoint();
            movement.DuckMove(waypoints[waypointIndex].position);
        }
    }

    private void MoveToNextPatrolPoint()
    {
        if (currentGroup != null)
        {
            Transform point = GetRandomPoint();
            if (point != null) movement.DuckMove(point.position);
        }
        else
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            movement.DuckMove(waypoints[waypointIndex].position);
        }
    }

    private Transform FindNearestPatrolGroup()
    {
        if (patrolGroups == null) return null;

        Transform nearest = null;
        float shortestDistance = Mathf.Infinity;

        foreach (Transform group in patrolGroups)
        {
            if (group == null || group.childCount == 0) continue;

            float distance = Vector3.Distance(transform.position, group.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearest = group;
            }
        }

        return nearest;
    }

    private Transform GetRandomPoint()
    {
        if (currentGroup == null || currentGroup.childCount == 0) return null;

        if (currentGroup.childCount == 1)
        {
            prevPoint = currentGroup.GetChild(0);
            return prevPoint;
        }

        Transform newPoint;

        do
        {
            int index = Random.Range(0, currentGroup.childCount);
            newPoint = currentGroup.GetChild(index);
        } while (newPoint == prevPoint);

        prevPoint = newPoint;

        return newPoint;
    }

    private int GetNearestWaypoint()
    {
        int nearest = 0;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < waypoints.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, waypoints[i].position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = i;
            }
        }

        return nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radiusAttack);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(Application.isPlaying ? homePosition : transform.position, wanderRadius);
    }
}