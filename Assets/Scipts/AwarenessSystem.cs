using UnityEngine;

namespace ShadowBlossom
{
    public enum AwarenessState { Unaware, Suspicious, Alert, Combat }

    public class AwarenessSystem : MonoBehaviour
    {
        [Range(0, 100)] public float awareness = 0f;
        public AwarenessState state = AwarenessState.Unaware;
        public float decayRate = 5f;
        public float suspicionThreshold = 20f;
        public float alertThreshold = 60f;
        public float combatThreshold = 85f;

        public delegate void AwarenessChanged(AwarenessState newState);
        public event AwarenessChanged OnStateChanged;

        private void Update()
        {
            if (awareness > 0f)
            {
                awareness = Mathf.Max(0f, awareness - decayRate * Time.deltaTime);
                UpdateState();
            }
        }

        public void AddAwareness(float amount)
        {
            awareness = Mathf.Clamp(awareness + amount, 0f, 100f);
            UpdateState();
        }

        private void UpdateState()
        {
            AwarenessState newState = AwarenessState.Unaware;
            if (awareness >= combatThreshold) newState = AwarenessState.Combat;
            else if (awareness >= alertThreshold) newState = AwarenessState.Alert;
            else if (awareness >= suspicionThreshold) newState = AwarenessState.Suspicious;

            if (newState != state)
            {
                state = newState;
                OnStateChanged?.Invoke(state);
            }
        }
    }
}
