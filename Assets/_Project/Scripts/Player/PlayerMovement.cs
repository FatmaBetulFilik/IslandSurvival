using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IslandSurvival.Player
{
    public class PlayerMovement : NetworkBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _lookSensitivity = 0.15f;
        [SerializeField] private Transform _cameraTransform;

        private float _pitch;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner) return;

            if (_cameraTransform == null)
            {
                var cam = GetComponentInChildren<Camera>();
                if (cam != null) _cameraTransform = cam.transform;
            }
        }

        private void Update()
        {
            if (!IsOwner) return;

            // WASD ile hareket
            var kb = Keyboard.current;
            if (kb != null)
            {
                Vector3 move = Vector3.zero;
                if (kb.wKey.isPressed) move += transform.forward;
                if (kb.sKey.isPressed) move -= transform.forward;
                if (kb.dKey.isPressed) move += transform.right;
                if (kb.aKey.isPressed) move -= transform.right;

                if (move.sqrMagnitude > 0f)
                {
                    transform.position += move.normalized * (_moveSpeed * Time.deltaTime);
                }
            }

            // Sağ tık basılı tutarak fare ile etrafa bakma
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                transform.Rotate(Vector3.up * (delta.x * _lookSensitivity));

                if (_cameraTransform != null)
                {
                    _pitch = Mathf.Clamp(_pitch - delta.y * _lookSensitivity, -80f, 80f);
                    _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
                }
            }
        }
    }
}