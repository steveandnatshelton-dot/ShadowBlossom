using UnityEngine;

namespace ShadowBlossom
{
    public class StealthProfile : MonoBehaviour
    {
        public float shadowThreshold = 30f;
        public float brightThreshold = 80f;
        public float unawareCritBonus = 1.0f; // +100%
        public float awareCritBonus = 0.25f;
        public float engagedCritPenalty = -0.15f;

        public float GetAwarenessMultiplier()
        {
            float lux = LuxGridManager.Instance ? LuxGridManager.Instance.SampleLux(transform.position) : 0f;
            if (lux < shadowThreshold) return 0.5f;
            if (lux > brightThreshold) return 2f;
            return 1f;
        }
    }
}
