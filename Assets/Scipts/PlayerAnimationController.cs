using UnityEngine;

namespace ShadowBlossom
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimationController : MonoBehaviour
    {
        private Animator _animator;
        private PlayerController _controller;
        private PlayerCombat _combat;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int SneakHash = Animator.StringToHash("Sneak");
        private static readonly int DashHash = Animator.StringToHash("Dash");
        private static readonly int LightHash = Animator.StringToHash("LightAttack");
        private static readonly int HeavyHash = Animator.StringToHash("HeavyAttack");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _controller = GetComponent<PlayerController>();
            _combat = GetComponent<PlayerCombat>();
            _combat.onAttackStarted += HandleAttack;
        }

        private void Update()
        {
            float speed = _controller.CurrentSpeedNormalized;
            _animator.SetFloat(SpeedHash, speed);
            _animator.SetBool(SneakHash, _controller.IsSneaking);
            if (_controller.IsDashing)
            {
                _animator.SetTrigger(DashHash);
            }
        }

        private void HandleAttack(bool heavy)
        {
            _animator.SetTrigger(heavy ? HeavyHash : LightHash);
        }
    }
}
