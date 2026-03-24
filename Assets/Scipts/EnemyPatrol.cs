using UnityEngine;
using UnityEngine.AI;

namespace ShadowBlossom
{
    public class EnemyPatrol : MonoBehaviour
    {
        public Transform[] waypoints;
        public float waitTime = 3f;
        public bool loop = true;

        private NavMeshAgent _agent;
        private int _index;
        private float _waitTimer;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            if (waypoints.Length > 0)
                _agent.SetDestination(waypoints[0].position);
        }

        private void Update()
        {
            if (waypoints.Length == 0) return;

            if (!_agent.pathPending && _agent.remainingDistance <= 0.3f)
            {
                _waitTimer += Time.deltaTime;
                if (_waitTimer >= waitTime)
                {
                    _index++;
                    if (_index >= waypoints.Length)
                    {
                        _index = loop ? 0 : waypoints.Length - 1;
                        if (!loop) System.Array.Reverse(waypoints);
                    }
                    _agent.SetDestination(waypoints[_index].position);
                    _waitTimer = 0f;
                }
            }
        }
    }
}
