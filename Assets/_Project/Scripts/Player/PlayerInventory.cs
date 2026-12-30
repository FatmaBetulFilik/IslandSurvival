using Unity.Netcode;
using UnityEngine;

namespace IslandSurvival.Player
{
    public class PlayerInventory : NetworkBehaviour
    {
        public readonly NetworkVariable<int> StoneCount = new(0);

        public void ServerAddStone(int amount)
        {
            if (!IsServer) return;
            StoneCount.Value += amount;
            Debug.Log($"[Server] Oyuncu {OwnerClientId} kaya topladı. Toplam: {StoneCount.Value}");
        }

        public bool ServerTryConsumeStone(int amount)
        {
            if (!IsServer) return false;
            if (StoneCount.Value < amount) return false;

            StoneCount.Value -= amount;
            return true;
        }
    }
}