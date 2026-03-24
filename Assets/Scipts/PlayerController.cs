using UnityEngine;

namespace ShadowBlossom
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 4f;
        public float sprintSpeed = 6f;
        public float sneakSpeed = 2.5f;
        public float rotationSpeed = 720f;

        [Header("Dash")]
        public float dashDistance = 5f;
        public float dashCooldown = 3f;
        public AnimationCurve dashCurve;

        private CharacterController _controller;
        private Camera _cam;
        private float _dashTimer;
        private bool _isDashing;
        private float _dashTime;
        private Vector3 _dashDir;
        private float _currentSpeed;

        public bool IsSneaking { get; private set; }
        public bool IsDashing => _isDashing;
        public float CurrentSpeedNormalized => Mathf.InverseLerp(0f, sprintSpeed, _currentSpeed);

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _cam = Camera.main;
        }

        private void Update()
        {
            if (_isDashing)
            {
                ProcessDash();
                return;
            }

            Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            bool sprint = Input.GetKey(KeyCode.LeftShift);
            IsSneaking = Input.GetKey(KeyCode.LeftControl);
            float speed = walkSpeed;
            if (sprint) speed = sprintSpeed;
            if (IsSneaking) speed = sneakSpeed;

            Vector3 camForward = Vector3.Scale(_cam.transform.forward, new Vector3(1, 0, 1)).normalized;
            Vector3 move = camForward * input.y + _cam.transform.right * input.x;
            if (move.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(move), rotationSpeed * Time.deltaTime);
                _controller.SimpleMove(move.normalized * speed);
                _currentSpeed = speed;
            }
            else
            {
                _currentSpeed = 0f;
            }

            if (Input.GetKeyDown(KeyCode.Space) && _dashTimer <= 0f)
            {
                StartDash(move);
            }

            if (_dashTimer > 0f)
                _dashTimer -= Time.deltaTime;
        }

        private void StartDash(Vector3 moveDir)
        {
            if (moveDir.sqrMagnitude < 0.1f)
                moveDir = transform.forward;

            _dashDir = moveDir.normalized;
            _dashTime = 0f;
            _isDashing = true;
            _dashTimer = dashCooldown;
        }

        private void ProcessDash()
        {
            _dashTime += Time.deltaTime;
            float normalized = Mathf.Clamp01(_dashTime / 0.25f);
            float distance = dashCurve.Evaluate(normalized) * dashDistance;
            Vector3 delta = _dashDir * distance * Time.deltaTime / 0.25f;
            _controller.Move(delta);
            if (normalized >= 1f)
            {
                _isDashing = false;
            }
        }
    }
}
