using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SoundEmitter))]
public class FoxController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float turnSpeed = 720f;
    public KeyCode runKey = KeyCode.LeftShift;
    public Transform cameraTransform;

    [Header("Sound radius (how far the noise travels)")]
    public float walkSoundRadius = 3f;
    public float runSoundRadius = 8f;
    public float attackSoundRadius = 6f;

    [Header("Footstep timing")]
    public float walkStepInterval = 0.5f;
    public float runStepInterval = 0.3f;

    [Header("Attack")]
    public KeyCode attackKey = KeyCode.Space;
    public float attackCooldown = 0.8f;
    public float attackDamage = 25f;
    public float attackRange = 1.5f;
    [Range(0, 360)] public float attackAngle = 120f;
    public LayerMask maskTarget;

    [Header("Animation (optional)")]
    private Animator animator;

    private Rigidbody rb;
    private SoundEmitter soundEmitter;

    private Vector3 moveDirection;
    private bool isRunning;
    private float stepTimer;
    private float attackTimer;
    private float stunTimer;

    public bool IsMoving { get { return moveDirection.sqrMagnitude > 0.01f; } }
    public bool IsRunning { get { return IsMoving && isRunning; } }
    public bool IsStunned { get { return stunTimer > 0f; } }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        soundEmitter = GetComponent<SoundEmitter>();
        animator = GetComponent<Animator>();

        rb.constraints = RigidbodyConstraints.FreezeRotation;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        ReadMovementInput();
        HandleFootsteps();
        HandleAttack();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        if (IsStunned)
        {
            stunTimer -= Time.fixedDeltaTime;

            Vector3 slide = rb.linearVelocity;
            slide.x *= 0.9f;
            slide.z *= 0.9f;
            rb.linearVelocity = slide;
            return;
        }

        float speed = IsRunning ? runSpeed : walkSpeed;

        Vector3 velocity = moveDirection * speed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        if (IsMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        }
    }

    private void ReadMovementInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        if (cameraTransform != null)
        {
            forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.01f)
                forward = Vector3.ProjectOnPlane(cameraTransform.up, Vector3.up);

            right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up);

            forward.Normalize();
            right.Normalize();
        }

        moveDirection = right * horizontal + forward * vertical;
        if (moveDirection.sqrMagnitude > 1f) moveDirection.Normalize();

        isRunning = Input.GetKey(runKey);
    }

    private void HandleFootsteps()
    {
        if (!IsMoving || IsStunned)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;
        if (stepTimer > 0f) return;

        if (IsRunning)
        {
            soundEmitter.EmitSound(runSoundRadius);
            stepTimer = runStepInterval;
        }
        else
        {
            soundEmitter.EmitSound(walkSoundRadius);
            stepTimer = walkStepInterval;
        }
    }

    private void HandleAttack()
    {
        attackTimer -= Time.deltaTime;

        if (IsStunned) return;

        if (Input.GetKeyDown(attackKey) && attackTimer <= 0f)
        {
            attackTimer = attackCooldown;
            soundEmitter.EmitSound(attackSoundRadius);

            if (animator != null) animator.SetTrigger("Attack");

            Health target = FindAttackTarget();
            if (target != null) target.TakeDamage(attackDamage);
        }
    }

    private Health FindAttackTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange, maskTarget);

        Health bestTarget = null;
        float bestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health == null || health.IsDead || health.isImmune) continue;

            Vector3 direction = health.transform.position - transform.position;
            direction.y = 0f;

            if (Vector3.Angle(transform.forward, direction) > attackAngle / 2f) continue;

            float distance = direction.magnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestTarget = health;
            }
        }

        return bestTarget;
    }

    public void Knockback(Vector3 direction, float force, float duration)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) direction = -transform.forward;

        Vector3 velocity = direction.normalized * force;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        stunTimer = duration;
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        Vector3 flatVelocity = rb.linearVelocity;
        flatVelocity.y = 0f;

        animator.SetFloat("Speed", flatVelocity.magnitude);
        animator.SetBool("IsRunning", IsRunning);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}