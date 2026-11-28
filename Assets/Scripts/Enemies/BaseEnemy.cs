using UnityEngine;
using UnityEngine.AI;

public class BaseEnemy : MonoBehaviour
{
    [Header("Посилання")]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private Transform target;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Патрулювання")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float patrolWaitTime = 2f;

    [Header("Детекція")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float loseRange = 20f;
    [SerializeField] private float chaseSpeed = 4f;

    [Header("Прицілювання (тільки горизонтальне)")]
    [SerializeField] private float turretRotationSpeed = 5f;
    [Tooltip("Підказка")] 
    [SerializeField] private float shootAngle = 10f;
    [Tooltip("true — ствол завжди рівний у світі (не нахиляється на схилах). false — вежа нахиляється разом з корпусом.")]
    [SerializeField] private bool keepTurretWorldLevel = true;

    private NavMeshAgent agent;
    private TankShooter shooter;

    private int currentPatrolIndex;
    private float waitTimer;
    private bool isWaiting;
    private bool isChasing;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        shooter = GetComponent<TankShooter>();

        if (agent != null)
            agent.speed = patrolSpeed;

        GoToNextPoint();
    }

    private void Update()
    {
        CheckTarget();

        if (isChasing) Chase();
        else Patrol();

        AimAtPlayer();

        if (shooter != null && IsAimedAtTarget())
            shooter.TryShoot();
    }

    // --- Стан: патруль / переслідування ---
    private void CheckTarget()
    {
        if (target == null) return;

        float dist = Vector3.Distance(transform.position, target.position);

        if (!isChasing && dist <= detectionRange)
        {
            isChasing = true;
            isWaiting = false;
            if (agent != null) agent.speed = chaseSpeed;
        }
        else if (isChasing && dist > loseRange)
        {
            isChasing = false;
            if (agent != null) agent.speed = patrolSpeed;
            GoToNextPoint();
        }
    }

    // --- Патрулювання ---
    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                GoToNextPoint();
            }
            return;
        }

        if (agent != null && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            isWaiting = true;
            waitTimer = patrolWaitTime;
        }
    }

    private void GoToNextPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 || agent == null) return;
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
    }

    // --- Переслідування ---
    private void Chase()
    {
        if (target == null || agent == null) return;

        float dist = Vector3.Distance(transform.position, target.position);

        if (dist > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }

    // ─────────── Наведення ЛИШЕ по горизонталі (Y-вісь), без нахилу ствола ───────────
    private void AimAtPlayer()
    {
        if (turretPivot == null || target == null) return;

        Vector3 toTarget = target.position - turretPivot.position;
        toTarget.y = 0f;                    // ← прибираємо вертикальну складову (pitch)

        if (toTarget.sqrMagnitude < 0.0001f) return;

        Quaternion desiredRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);

        if (keepTurretWorldLevel)
        {
            // Обертання у СВІТОВИХ координатах — ствол завжди горизонтальний,
            // навіть якщо корпус танка нахилений на схилі.
            turretPivot.rotation = Quaternion.RotateTowards(
                turretPivot.rotation,
                desiredRot,
                turretRotationSpeed * Time.deltaTime);
        }
        else
        {
            // Обертання у ЛОКАЛЬНИХ координатах — вежа йде за нахилом корпусу.
            Vector3 localDir = turretPivot.parent != null
                ? turretPivot.parent.InverseTransformDirection(toTarget)
                : toTarget;
            localDir.y = 0f;

            if (localDir.sqrMagnitude < 0.0001f) return;

            Quaternion localRot = Quaternion.LookRotation(localDir.normalized, Vector3.up);
            turretPivot.localRotation = Quaternion.RotateTowards(
                turretPivot.localRotation,
                localRot,
                turretRotationSpeed * Time.deltaTime);
        }
    }

    private bool IsAimedAtTarget()
    {
        if (turretPivot == null || target == null) return false;

        Vector3 dir = target.position - turretPivot.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f) return false;

        // forward вежі теж проектуємо на горизонтальну площину
        Vector3 turretForward = turretPivot.forward;
        turretForward.y = 0f;

        if (turretForward.sqrMagnitude < 0.0001f) return false;

        return Vector3.Angle(turretForward.normalized, dir.normalized) <= shootAngle;
    }

    // --- Гізмо: тільки статичні зони ---
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}