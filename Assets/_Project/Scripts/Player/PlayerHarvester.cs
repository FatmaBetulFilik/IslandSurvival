using IslandSurvival.World;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IslandSurvival.Player
{
    /// <summary>
    /// Lets the owner hit the closest resource in front of the character.
    /// </summary>
    public class PlayerHarvester : NetworkBehaviour
    {
        [SerializeField] private InputAction _hitAction =
            new("Hit", InputActionType.Button, "<Keyboard>/f");
        [SerializeField] private float _hitInterval = 0.6f;
        [SerializeField] private float _reach = 1f;
        [SerializeField] private float _radius = 1.25f;
        [SerializeField] private float _hitHeight = 1f;

        private readonly Collider[] _hits = new Collider[32];
        private float _nextHitTime;

        public override void OnNetworkSpawn()
        {
            if (IsOwner) _hitAction.Enable();
        }

        public override void OnNetworkDespawn()
        {
            _hitAction.Disable();
        }

        private void Update()
        {
            if (!IsSpawned || !IsOwner) return;
            if (!_hitAction.IsPressed() || Time.time < _nextHitTime) return;

            _nextHitTime = Time.time + _hitInterval;

            ResourceNode node = FindClosestNode();
            if (node != null) node.RequestHit();
        }

        private ResourceNode FindClosestNode()
        {
            Vector3 center = transform.position
                + Vector3.up * _hitHeight
                + transform.forward * _reach;
            int count = Physics.OverlapSphereNonAlloc(center, _radius, _hits);

            ResourceNode closest = null;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                ResourceNode node = _hits[i].GetComponentInParent<ResourceNode>();
                if (node == null) continue;

                float distance = (_hits[i].ClosestPoint(center) - center).sqrMagnitude;
                if (distance >= closestDistance) continue;

                closest = node;
                closestDistance = distance;
            }

            return closest;
        }
    }
}