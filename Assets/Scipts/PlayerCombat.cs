using UnityEngine;

namespace ShadowBlossom
{
    public class PlayerCombat : MonoBehaviour
    {
        [System.Serializable]
        public struct Attack
        {
            public string name;
            public float damage;
            public float duration;
            public float cooldown;
            public AnimationClip clip;
        }

        public Attack lightAttack;
        public Attack heavyAttack;
        public LayerMask hitMask;
        public float hitRadius = 1.5f;

        private float _lightTimer;
        private float _heavyTimer;

        private void Update()
        {
            if (_lightTimer > 0f) _lightTimer -= Time.deltaTime;
            if (_heavyTimer > 0f) _heavyTimer -= Time.deltaTime;

            if (Input.GetMouseButtonDown(0))
            {
                TryAttack(lightAttack, ref _lightTimer);
            }
            else if (Input.GetMouseButtonDown(1))
            {
                TryAttack(heavyAttack, ref _heavyTimer);
            }
        }

        private Attack _queuedAttack;

        public System.Action<bool> onAttackStarted;
        private Attack _queuedAttack;

        private void TryAttack(Attack attack, ref float timer)
        {
            if (timer > 0f) return;
            timer = attack.cooldown;
            _queuedAttack = attack;
            onAttackStarted?.Invoke(attack.name == heavyAttack.name);
            Invoke(nameof(PerformAttack), attack.duration * 0.5f);
        }

        private void PerformAttack()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward * hitRadius * 0.5f, hitRadius, hitMask);
            foreach (var col in hits)
            {
                if (col.TryGetComponent(out Damageable dmg))
                {
                    dmg.ApplyDamage(_queuedAttack.damage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + transform.forward * hitRadius * 0.5f, hitRadius);
        }
    }
}
