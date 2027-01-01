using IslandSurvival.Player;
using Unity.Netcode;
using UnityEngine;

namespace IslandSurvival.World
{
    /// <summary>
    /// A rock or tree that breaks after several hits and gives resources
    /// to the player who lands the last one.
    /// </summary>
    public class ResourceNode : NetworkBehaviour
    {
        [SerializeField] private ResourceType _resourceType = ResourceType.Stone;
        [SerializeField, Min(1)] private int _amount = 3;
        [SerializeField, Min(1)] private int _hitsToBreak = 3;
        [SerializeField] private float _maxHitDistance = 3f;
        [SerializeField, Range(0.1f, 1f)] private float _minScale = 0.6f;

        // State, not an event: late joiners must see damaged rocks too.
        private readonly NetworkVariable<int> _hitsRemaining = new();

        private Collider _collider;
        private Vector3 _initialScale;

        private void Awake()
        {
            _collider = GetComponentInChildren<Collider>();
            _initialScale = transform.localScale;
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer) _hitsRemaining.Value = _hitsToBreak;

            _hitsRemaining.OnValueChanged += HandleHitsChanged;
            UpdateVisual();
        }

        public override void OnNetworkDespawn()
        {
            _hitsRemaining.OnValueChanged -= HandleHitsChanged;

            // Also runs for players who join after the rock was broken.
            gameObject.SetActive(false);
        }

        /// <summary>Called on a client. The server decides if the hit counts.</summary>
        public void RequestHit() => RequestHitRpc();

        [Rpc(SendTo.Server)]
        private void RequestHitRpc(RpcParams rpcParams = default)
        {
            // Two players can land the last hit at almost the same time.
            if (!IsSpawned || _hitsRemaining.Value <= 0) return;

            ulong senderId = rpcParams.Receive.SenderClientId;
            if (!NetworkManager.ConnectedClients.TryGetValue(senderId, out NetworkClient client)) return;

            NetworkObject player = client.PlayerObject;
            if (player == null || !ServerIsCloseEnough(player.transform.position)) return;
            if (!player.TryGetComponent(out PlayerInventory inventory)) return;

            _hitsRemaining.Value--;
            if (_hitsRemaining.Value > 0) return;

            inventory.ServerAdd(_resourceType, _amount);
            // Scene objects must stay in memory so late joiners are told to hide them.
            NetworkObject.Despawn(!NetworkObject.InScenePlaced);
        }

        private bool ServerIsCloseEnough(Vector3 playerPosition)
        {
            // Measure to the surface, because the center of a big rock is far away.
            Vector3 closestPoint = _collider.ClosestPoint(playerPosition);
            return Vector3.Distance(playerPosition, closestPoint) <= _maxHitDistance;
        }

        private void HandleHitsChanged(int previous, int current) => UpdateVisual();

        private void UpdateVisual()
        {
            float remaining = (float)_hitsRemaining.Value / _hitsToBreak;
            transform.localScale = _initialScale * Mathf.Lerp(_minScale, 1f, remaining);
        }
    }
}