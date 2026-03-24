using UnityEngine;

namespace ShadowBlossom
{
    public class LightEmitter : MonoBehaviour
    {
        public float radius = 6f;
        public float intensity = 50f;

        private void LateUpdate()
        {
            if (LuxGridManager.Instance == null) return;
            LuxGridManager.Instance.AddLight(transform.position, radius, intensity);
        }
    }
}
