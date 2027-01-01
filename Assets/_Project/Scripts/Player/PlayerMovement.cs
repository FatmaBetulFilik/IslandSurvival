using IslandSurvival.Characters;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IslandSurvival.Player
{
    /// <summary>
    /// Reads the owner's input and drives the CharacterMotor and camera.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class PlayerMovement : NetworkBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _lookAction;
        [SerializeField] private InputActionReference _sprintAction;
        [SerializeField] private InputAction _holdToLook =
            new("HoldToLook", InputActionType.Button, "<Mouse>/rightButton");

        [Header("Camera")]
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private float _lookSensitivity = 0.15f;
        [SerializeField] private float _maxPitch = 80f;

        [Header("Spawn")]
        [SerializeField] private string _spawnPointName = "SpawnPoint";
        [SerializeField] private float _spawnSpacing = 1.5f;

        private CharacterMotor _motor;
        private float _pitch;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
        }

        public override void OnNetworkSpawn()
        {
            // Other players are moved by NetworkTransform, and only the
            // owner's camera and audio listener may be active.
            _motor.SetSimulated(IsOwner);
            _cameraTransform.gameObject.SetActive(IsOwner);

            if (!IsOwner) return;

            _pitch = _cameraTransform.localEulerAngles.x;
            _moveAction.action.Enable();
            _lookAction.action.Enable();
            _sprintAction.action.Enable();
            _holdToLook.Enable();
            MoveToSpawnPoint();
        }

        public override void OnNetworkDespawn()
        {
            _holdToLook.Disable();
        }

        private void Update()
        {
            if (!IsSpawned || !IsOwner) return;

            UpdateLook();

            Vector2 input = _moveAction.action.ReadValue<Vector2>();
            Vector3 direction = transform.right * input.x + transform.forward * input.y;
            _motor.Move(direction, _sprintAction.action.IsPressed());
        }

        private void UpdateLook()
        {
            if (!_holdToLook.IsPressed()) return;

            Vector2 delta = _lookAction.action.ReadValue<Vector2>() * _lookSensitivity;
            transform.Rotate(Vector3.up * delta.x);

            _pitch = Mathf.Clamp(_pitch - delta.y, -_maxPitch, _maxPitch);
            _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void MoveToSpawnPoint()
        {
            GameObject spawnPoint = GameObject.Find(_spawnPointName);
            if (spawnPoint == null) return;

            // Offset each player so they do not spawn inside each other.
            Vector3 offset = Vector3.right * (OwnerClientId * _spawnSpacing);
            _motor.Teleport(spawnPoint.transform.position + offset);
        }
    }
}