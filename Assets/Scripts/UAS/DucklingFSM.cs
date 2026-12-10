using UnityEngine;

public class DucklingFSM : MonoBehaviour
{
    public enum State
    {
        Idle, Play, Alert, Flee
    }

    public State currentState;

    public float minPlayInterval = 5f;
    public float maxPlayInterval = 8f;
    private float playTimer;
    public float minPlayDuration = 5f;
    public float maxPlayDuration = 10f;
    private float playCountdown;

    private Sensor sensor;

    public Transform fox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sensor = GetComponent<Sensor>();

        ChangeState(State.Idle);
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case State.Idle:
                CheckIdle();
                break;

            case State.Play:
                CheckPlay();
                break;

            case State.Alert:
                CheckAlert();
                break;

            case State.Flee:
                CheckFlee();
                break;
        }
    }

    private void CheckIdle()
    {
        if (sensor.isFoxSeen) ChangeState(State.Flee);
        else if (sensor.isFoxHeard) ChangeState(State.Alert);
        else
        {
            playTimer -= Time.deltaTime;

            if (playTimer <= 0f) ChangeState(State.Play);
        }
    }

    private void CheckPlay()
    {
        if (sensor.isFoxSeen) ChangeState(State.Flee);
        else if (sensor.isFoxHeard) ChangeState(State.Alert);
        else
        {
            playCountdown -= Time.deltaTime;

            if (playCountdown <= 0f) ChangeState(State.Idle);
        }
    }

    private void CheckAlert()
    {
        if (sensor.isFoxSeen) ChangeState(State.Flee);
        else if (!sensor.isFoxHeard) ChangeState(State.Idle);
    }

    private void CheckFlee()
    {
        if (!sensor.isFoxSeen && !sensor.isFoxHeard) ChangeState(State.Idle);
    }

    private void ChangeState(State newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        if (currentState == State.Idle)
        {
            if (playTimer <= 0f)
                playTimer = Random.Range(minPlayInterval, maxPlayInterval);
        }
        if (currentState == State.Play) playCountdown = Random.Range(minPlayDuration, maxPlayDuration);
    }
}
