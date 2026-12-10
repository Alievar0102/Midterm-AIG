using UnityEngine;

public class MotherDuck : MonoBehaviour
{
    [Header("Speed per state")]
    public float speedIdle = 1.5f;
    public float speedPatrol = 2f;
    public float speedInvestigate = 3f;
    public float speedChase = 5f;

    [Header("Ram attack")]
    public float attackDamage = 25f;
    public float attackCooldown = 1.5f;
    public float knockbackForce = 8f;
    public float stunDuration = 0.4f;

    public Transform fox;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
