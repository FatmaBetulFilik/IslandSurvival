using UnityEngine;

namespace IslandSurvival.Characters
{
    /// <summary>
    /// Moves a character with gravity and collisions. It does not know who
    /// controls it, so players and AI can share it.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : MonoBehaviour
    {
        // Small downward speed that keeps the character stuck to slopes.
        private const float GroundedVerticalSpeed = -2f;

        [SerializeField] private float _walkSpeed = 2.5f;
        [SerializeField] private float _runSpeed = 5f;
        [SerializeField] private float _gravity = -20f;

        private CharacterController _controller;
        private float _verticalSpeed;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        /// <summary>Call once per frame, even with zero input, so gravity applies.</summary>
        public void Move(Vector3 worldDirection, bool isRunning = false)
        {
            if (_controller.isGrounded && _verticalSpeed < 0f)
            {
                _verticalSpeed = GroundedVerticalSpeed;
            }

            _verticalSpeed += _gravity * Time.deltaTime;

            float speed = isRunning ? _runSpeed : _walkSpeed;
            Vector3 velocity = Vector3.ClampMagnitude(worldDirection, 1f) * speed;
            velocity.y = _verticalSpeed;
            _controller.Move(velocity * Time.deltaTime);
        }

        /// <summary>Places the character at a position without moving through the world.</summary>
        public void Teleport(Vector3 position)
        {
            // An enabled CharacterController can override direct position changes.
            bool wasEnabled = _controller.enabled;
            _controller.enabled = false;
            transform.position = position;
            _controller.enabled = wasEnabled;
            _verticalSpeed = 0f;
        }

        /// <summary>Turn off on machines that only display this character.</summary>
        public void SetSimulated(bool isSimulated)
        {
            _controller.enabled = isSimulated;
        }
    }
}