using UnityEngine;

namespace ShadowBlossom
{
    public class Damageable : MonoBehaviour
    {
        public float maxHealth = 100f;
        public float currentHealth;

        public delegate void Damaged(float amount);
        public event Damaged OnDamaged;
        public event System.Action OnDeath;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void ApplyDamage(float amount)
        {
            currentHealth = Mathf.Max(0f, currentHealth - amount);
            OnDamaged?.Invoke(amount);
            if (currentHealth <= 0f)
            {
                OnDeath?.Invoke();
            }
        }
    }
}
