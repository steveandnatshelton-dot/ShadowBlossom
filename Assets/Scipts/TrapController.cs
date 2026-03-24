using System.Collections;
using UnityEngine;

namespace ShadowBlossom
{
    public enum TrapState { Dormant, Armed, Triggered }

    public class TrapController : MonoBehaviour
    {
        public TrapState state = TrapState.Dormant;
        public float disarmDuration = 3f;
        public float rearmDuration = 2f;
        public float damage = 40f;
        public ParticleSystem triggerFx;

        private bool _busy;

        public void StartDisarm(MonoBehaviour runner)
        {
            if (_busy || state == TrapState.Dormant) return;
            runner.StartCoroutine(DisarmRoutine());
        }

        public void StartRearm(MonoBehaviour runner)
        {
            if (_busy || state == TrapState.Armed) return;
            runner.StartCoroutine(RearmRoutine());
        }

        private IEnumerator DisarmRoutine()
        {
            _busy = true;
            yield return new WaitForSeconds(disarmDuration);
            state = TrapState.Dormant;
            _busy = false;
        }

        private IEnumerator RearmRoutine()
        {
            _busy = true;
            yield return new WaitForSeconds(rearmDuration);
            state = TrapState.Armed;
            _busy = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (state != TrapState.Armed) return;
            if (!other.CompareTag("Enemy")) return;

            state = TrapState.Triggered;
            triggerFx?.Play();
            // TODO: damage enemy + player if in blast radius
        }
    }
}
