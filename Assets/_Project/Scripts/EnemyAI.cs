using UnityEngine;
using UnityEngine.AI;

namespace Platformer
{
    public enum EnemyState { Idle, Patrol, Chase, Attack, Dead }

    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(HPscript))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Target & Waypoints")]
        [SerializeField] private Transform targetPlayer;
        [SerializeField] private Transform[] waypoints;

        [Header("Detection & Combat")]
        [SerializeField] private float sightRadius = 12f;
        [SerializeField] private float meleeRange = 2f;
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float timeBetweenAttacks = 1.5f;

        private NavMeshAgent navAgent;
        private HPscript hp;
        private Animator animator;

        private EnemyState state = EnemyState.Idle;
        private int currentWaypointIndex;
        private float attackCooldownTimer;

        private void Awake()
        {
            navAgent = GetComponent<NavMeshAgent>();
            hp = GetComponent<HPscript>();
            animator = GetComponent<Animator>();

            // Auto-find player if not assigned
            if (targetPlayer == null)
            {
                GameObject foundPlayer = GameObject.FindWithTag("Player");
                if (foundPlayer != null) targetPlayer = foundPlayer.transform;
            }
        }

        private void Start()
        {
            // Start either patrolling or idling
            state = (waypoints != null && waypoints.Length > 0) ? EnemyState.Patrol : EnemyState.Idle;
        }

        private void Update()
        {
            if (hp.currentHealth <= 0)
            {
                if (state != EnemyState.Dead)
                    Die();
                return;
            }

            float distToPlayer = targetPlayer ? Vector3.Distance(transform.position, targetPlayer.position) : Mathf.Infinity;

            animator.SetFloat("Speed", navAgent.velocity.magnitude);

            switch (state)
            {
                case EnemyState.Idle:
                    HandleIdle(distToPlayer);
                    break;

                case EnemyState.Patrol:
                    HandlePatrol(distToPlayer);
                    break;

                case EnemyState.Chase:
                    HandleChase(distToPlayer);
                    break;

                case EnemyState.Attack:
                    HandleAttack(distToPlayer);
                    break;

                case EnemyState.Dead:
                    // Dead enemies do nothing
                    break;
            }
        }

        #region State Handlers
        private void HandleIdle(float distance)
        {
            navAgent.isStopped = true;
            if (distance <= sightRadius)
                state = EnemyState.Chase;
        }

        private void HandlePatrol(float distance)
        {
            navAgent.isStopped = false;

            if (waypoints.Length > 0)
            {
                if (!navAgent.pathPending && navAgent.remainingDistance < 0.5f)
                {
                    currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                    navAgent.SetDestination(waypoints[currentWaypointIndex].position);
                }
            }

            if (distance <= sightRadius)
                state = EnemyState.Chase;
        }

        private void HandleChase(float distance)
        {
            navAgent.isStopped = false;
            if (targetPlayer != null)
                navAgent.SetDestination(targetPlayer.position);

            if (distance <= meleeRange)
                state = EnemyState.Attack;
            else if (distance > sightRadius * 1.2f)
                state = (waypoints.Length > 0) ? EnemyState.Patrol : EnemyState.Idle;
        }

        private void HandleAttack(float distance)
        {
            navAgent.isStopped = true;
            attackCooldownTimer -= Time.deltaTime;

            if (attackCooldownTimer <= 0f)
            {
                animator.SetTrigger("Attack");

                if (targetPlayer != null && Vector3.Distance(transform.position, targetPlayer.position) <= meleeRange)
                {
                    HPscript playerHP = targetPlayer.GetComponent<HPscript>();
                    if (playerHP != null)
                        playerHP.TakeDamage(Mathf.RoundToInt(attackDamage));
                }

                attackCooldownTimer = timeBetweenAttacks;
            }

            if (distance > meleeRange)
                state = EnemyState.Chase;
        }
        #endregion

        public void Die()
        {
            state = EnemyState.Dead;
            navAgent.isStopped = true;
            animator.SetTrigger("Die");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, sightRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, meleeRange);
        }
    }
}
