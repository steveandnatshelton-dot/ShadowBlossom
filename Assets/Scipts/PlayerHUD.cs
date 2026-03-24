using UnityEngine;
using UnityEngine.UI;

namespace ShadowBlossom
{
    public class PlayerHUD : MonoBehaviour
    {
        public Slider healthSlider;
        public Slider guardSlider;
        public Text ageText;
        public Text awarenessText;
        public AwarenessSystem awareness;
        public Damageable playerDamageable;

        public float guardMax = 100f;
        private float _guardCurrent;

        private void Awake()
        {
            if (playerDamageable != null)
            {
                healthSlider.maxValue = playerDamageable.maxHealth;
                healthSlider.value = playerDamageable.currentHealth;
                playerDamageable.OnDamaged += HandleDamaged;
            }
            if (awareness != null)
            {
                awareness.OnStateChanged += UpdateAwarenessLabel;
            }
            _guardCurrent = guardMax;
            guardSlider.maxValue = guardMax;
            guardSlider.value = guardMax;
        }

        public void SetAge(int years)
        {
            ageText.text = $"Age {years}";
        }

        public void ModifyGuard(float delta)
        {
            _guardCurrent = Mathf.Clamp(_guardCurrent + delta, 0f, guardMax);
            guardSlider.value = _guardCurrent;
        }

        private void HandleDamaged(float amount)
        {
            healthSlider.value = playerDamageable.currentHealth;
        }

        private void UpdateAwarenessLabel(AwarenessSystem.AwarenessState state)
        {
            awarenessText.text = state.ToString();
        }
    }
}
