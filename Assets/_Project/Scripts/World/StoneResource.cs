using IslandSurvival.Player;
using Unity.Netcode;
using UnityEngine;

namespace IslandSurvival.World
{
    public class StoneResource : NetworkBehaviour
    {
        [SerializeField] private int _stoneAmount = 1;
        [SerializeField] private float _maxGatherDistance = 4f;

        private bool _collected;

        public void TryGather() => RequestGatherRpc();

        [Rpc(SendTo.Server)]
        private void RequestGatherRpc(RpcParams rpcParams = default)
        {
            if (_collected) return;

            ulong senderId = rpcParams.Receive.SenderClientId;
            if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var client))
                return;

            var playerObj = client.PlayerObject;
            if (playerObj == null) return;

            if (Vector3.Distance(playerObj.transform.position, transform.position) > _maxGatherDistance)
                return;

            var inventory = playerObj.GetComponent<PlayerInventory>();
            if (inventory == null) return;

            _collected = true;
            inventory.ServerAddStone(_stoneAmount);
            NetworkObject.Despawn(true);
        }
    }
}