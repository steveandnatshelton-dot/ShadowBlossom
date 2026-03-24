using UnityEngine;
using UnityEngine.AI;

namespace ShadowBlossom
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAIController : MonoBehaviour
    {
        public enum AIState { Patrol, Investigate, Combat }

        public float investigateDuration = 5f;
        public float attackRange = 1.8f;
        public float attackCooldown = 1.2f;
        public float damage = 15f;

        private AIState _state;
        private float _investigateTimer;
        private float _attackTimer;
        private NavMeshAgent _agent;
        private EnemyPatrol _patrol;
        private AwarenessSystem _awareness;
        private Transform _player;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _patrol = GetComponent<EnemyPatrol>();
            _awareness = GetComponent<AwarenessSystem>();
            _awareness.OnStateChanged += HandleAwareness;
            _player = GameObject.FindWithTag("Player")?.transform;
        }

        private void Update()
        {
            switch (_state)
            {
                case AIState.Patrol:
                    break;
                case AIState.Investigate:
                    _investigateTimer += Time.deltaTime;
                    if (_investigateTimer >= investigateDuration)
                    {
                        _state = AIState.Patrol;
                        _patrol.enabled = true;
                    }
                    break;
                case AIState.Combat:
                    if (_player == null) break;
                    _agent.SetDestination(_player.position);
                    _attackTimer -= Time.deltaTime;
                    if (_attackTimer <= 0f && Vector3.Distance(transform.position, _player.position) <= attackRange)
                    {
                        _attackTimer = attackCooldown;
                        if (_player.TryGetComponent(out Damageable dmg))
                        {
                            dmg.ApplyDamage(damage);
                        }
                    }
                    break;
            }
        }

        private void HandleAwareness(AwarenessSystem.AwarenessState state)
        {
            if (state == AwarenessSystem.AwarenessState.Combat)
            {
                _state = AIState.Combat;
                _patrol.enabled = false;
            }
            else if (state == AwarenessSystem.AwarenessState.Alert || state == AwarenessSystem.AwarenessState.Suspicious)
            {
                _state = AIState.Investigate;
                _patrol.enabled = false;
                if (_player != null)
                {
                    _agent.SetDestination(_player.position);
                    _investigateTimer = 0f;
                }
            }
            else
            {
                _state = AIState.Patrol;
                _patrol.enabled = true;
            }
        }
    }
}
