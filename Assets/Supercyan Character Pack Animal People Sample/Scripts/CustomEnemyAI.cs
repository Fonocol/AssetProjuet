using UnityEngine;

public class CustomEnemyAI : MonoBehaviour
{
    [Header("Patrouille (A -> B -> C...)")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float patrolSpeed = 2.2f;

    [Header("Poursuite du Joueur")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float viewDistance = 5.5f;
    [SerializeField] private float viewAngle = 55f;
    [SerializeField] private float catchDistance = 0.8f;

    [Header("Évitement des murs (Capteurs)")]
    [SerializeField] private float wallDetectDistance = 1.2f;
    [SerializeField] private float turnSpeed = 8f;

    private Animator anim;
    private Transform player;
    private int currentWaypointIndex = 0;
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    private void Update()
    {
        if (player == null) return;

        bool canSee = CanSeePlayer();
        Vector3 targetPosition;
        float currentSpeed;

        if (canSee)
        {
            // Mode Poursuite : cible le joueur
            targetPosition = player.position;
            currentSpeed = chaseSpeed;

            if (Vector3.Distance(transform.position, player.position) <= catchDistance)
            {
                TriggerGameOver();
                return;
            }
        }
        else
        {
            // Mode Patrouille : cible le prochain point (A, B, C...)
            if (waypoints == null || waypoints.Length == 0)
            {
                if (anim != null) anim.SetBool(IsWalking, false);
                return;
            }

            Transform wp = waypoints[currentWaypointIndex];
            if (wp == null) return;

            targetPosition = wp.position;
            currentSpeed = patrolSpeed;

            Vector3 distToWp = targetPosition - transform.position;
            distToWp.y = 0f;
            if (distToWp.magnitude < 0.3f)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            }
        }

        MoveWithObstacleAvoidance(targetPosition, currentSpeed);
    }

    private void MoveWithObstacleAvoidance(Vector3 targetPos, float speed)
    {
        Vector3 desiredDir = (targetPos - transform.position);
        desiredDir.y = 0f;
        desiredDir.Normalize();

        Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;
        Vector3 leftSensor = Quaternion.Euler(0, -30f, 0) * transform.forward;
        Vector3 rightSensor = Quaternion.Euler(0, 30f, 0) * transform.forward;

        // Détection de mur devant ou sur les côtés (ignore le joueur)
        bool hitFront = IsWallAhead(rayOrigin, transform.forward, wallDetectDistance);
        bool hitLeft = IsWallAhead(rayOrigin, leftSensor, wallDetectDistance * 0.8f);
        bool hitRight = IsWallAhead(rayOrigin, rightSensor, wallDetectDistance * 0.8f);

        if (hitFront || hitLeft || hitRight)
        {
            // Si un mur est à gauche, il braque à droite (et inversement)
            if (hitLeft && !hitRight)
                desiredDir += transform.right * 1.5f;
            else if (hitRight && !hitLeft)
                desiredDir -= transform.right * 1.5f;
            else
                desiredDir += transform.right * 2f; // Demi-tour progressif si mur droit devant
        }

        desiredDir.Normalize();

        if (desiredDir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(desiredDir),
                turnSpeed * Time.deltaTime
            );
            transform.position += transform.forward * speed * Time.deltaTime;
            if (anim != null) anim.SetBool(IsWalking, true);
        }
    }

    private bool IsWallAhead(Vector3 origin, Vector3 direction, float distance)
    {
        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance))
        {
            // On considère comme obstacle tout ce qui n'est pas le joueur
            return !hit.collider.CompareTag("Player");
        }
        return false;
    }

    private bool CanSeePlayer()
    {
        Vector3 dirToPlayer = player.position - transform.position;
        dirToPlayer.y = 0f;
        float distance = dirToPlayer.magnitude;

        if (distance <= viewDistance)
        {
            float angle = Vector3.Angle(transform.forward, dirToPlayer.normalized);
            if (angle <= viewAngle)
            {
                if (!Physics.Raycast(transform.position + Vector3.up * 0.5f, dirToPlayer.normalized, out RaycastHit hit, distance)
                    || hit.collider.CompareTag("Player"))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void TriggerGameOver()
    {
        Debug.Log("Repéré ! Game Over.");

        LevelManager manager = FindAnyObjectByType<LevelManager>();
        if (manager != null) manager.DestroyLevels();

        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        foreach (Canvas c in canvases)
        {
            if (c.gameObject.name == "InGame") c.gameObject.SetActive(false);
            if (c.gameObject.name == "MainMenu") c.gameObject.SetActive(true);
        }
    }
}