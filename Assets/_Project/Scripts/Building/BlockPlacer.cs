using IslandSurvival.Player;
using IslandSurvival.World;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IslandSurvival.Building
{
    public class BlockPlacer : NetworkBehaviour
    {
        [Header("References")]
        [SerializeField] private NetworkObject _blockPrefab;
        [SerializeField] private GameObject _ghostPreviewPrefab;
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private PlayerInventory _inventory;

        [Header("Settings")]
        [SerializeField] private float _maxInteractDistance = 8f;
        [SerializeField] private float _gridSize = 1f;
        [SerializeField] private int _stoneCostPerBlock = 1;
        [SerializeField] private LayerMask _placementMask = ~0;

        private GameObject _currentGhost;
        private Vector3 _targetPosition;
        private bool _canPlace;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner) return;

            if (_playerCamera == null) _playerCamera = Camera.main;
            if (_inventory == null) _inventory = GetComponent<PlayerInventory>();

            if (_ghostPreviewPrefab != null)
            {
                _currentGhost = Instantiate(_ghostPreviewPrefab);
                _currentGhost.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsOwner || _playerCamera == null) return;

            // E tuşu ile yerden kaya toplama
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                TryGatherStone();
            }

            // Hayalet önizleme ve Sol Tık ile kaya blok koyma
            UpdateGhostPreview();

            if (_canPlace && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (_inventory != null && _inventory.StoneCount.Value >= _stoneCostPerBlock)
                {
                    RequestPlaceBlockRpc(_targetPosition);
                }
                else
                {
                    Debug.Log("Yeterli kaya yok! Önce yerdeki kayalara bakıp E tuşuna bas.");
                }
            }
        }

        private void TryGatherStone()
        {
            Ray ray = new Ray(_playerCamera.transform.position, _playerCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, _maxInteractDistance))
            {
                var stone = hit.collider.GetComponentInParent<StoneResource>();
                if (stone != null)
                {
                    stone.TryGather();
                }
            }
        }

        private void UpdateGhostPreview()
        {
            Ray ray = new Ray(_playerCamera.transform.position, _playerCamera.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, _maxInteractDistance, _placementMask))
            {
                // Çarpılan yüzeyin normaline göre bloğu tam üstüne veya yanına oturt
                Vector3 rawPos = hit.point + hit.normal * (_gridSize * 0.5f);
                _targetPosition = SnapToGrid(rawPos);
                _canPlace = true;

                if (_currentGhost != null)
                {
                    _currentGhost.SetActive(true);
                    _currentGhost.transform.position = _targetPosition;
                }
            }
            else
            {
                _canPlace = false;
                if (_currentGhost != null) _currentGhost.SetActive(false);
            }
        }

        private Vector3 SnapToGrid(Vector3 pos)
        {
            return new Vector3(
                Mathf.Round(pos.x / _gridSize) * _gridSize,
                Mathf.Round(pos.y / _gridSize) * _gridSize,
                Mathf.Round(pos.z / _gridSize) * _gridSize
            );
        }

        [Rpc(SendTo.Server)]
        private void RequestPlaceBlockRpc(Vector3 position, RpcParams rpcParams = default)
        {
            if (_blockPrefab == null || _inventory == null) return;

            if (Vector3.Distance(transform.position, position) > _maxInteractDistance + 2f)
                return;

            if (!_inventory.ServerTryConsumeStone(_stoneCostPerBlock))
                return;

            NetworkObject spawned = Instantiate(_blockPrefab, position, Quaternion.identity);
            spawned.Spawn();
        }

        public override void OnNetworkDespawn()
        {   
            if (IsOwner)
            {
                var spawnPoint = GameObject.Find("SpawnPoint");
                if (spawnPoint != null)
                {
                    transform.position = spawnPoint.transform.position;
                }
            }

            if (_currentGhost != null) Destroy(_currentGhost);
        }
    }
}