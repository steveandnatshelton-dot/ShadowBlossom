using UnityEngine;

namespace ShadowBlossom
{
    [RequireComponent(typeof(AwarenessSystem))]
    public class LineOfSightSensor : MonoBehaviour
    {
        public Transform eyePoint;
        public float viewDistance = 12f;
        public float fov = 90f;
        public LayerMask targetMask;
        public LayerMask obstructionMask;
        public float checkInterval = 0.1f;

        private AwarenessSystem _awareness;
        private float _timer;

        private void Awake()
        {
            _awareness = GetComponent<AwarenessSystem>();
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= checkInterval)
            {
                _timer = 0f;
                Scan();
            }
        }

        private void Scan()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, viewDistance, targetMask);
            foreach (var hit in hits)
            {
                Vector3 dir = (hit.transform.position - eyePoint.position).normalized;
                if (Vector3.Angle(transform.forward, dir) > fov * 0.5f) continue;
                float dist = Vector3.Distance(eyePoint.position, hit.transform.position);
                if (Physics.Raycast(eyePoint.position, dir, dist, obstructionMask)) continue;

                float luxMultiplier = 1f;
                if (hit.TryGetComponent(out StealthProfile profile))
                    luxMultiplier = profile.GetAwarenessMultiplier();

                _awareness.AddAwareness(15f * luxMultiplier);
                return;
            }
        }
    }
}
