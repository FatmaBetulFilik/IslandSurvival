using IslandSurvival.World;
using Unity.Netcode;

namespace IslandSurvival.Player
{
    /// <summary>Resources carried by one player. Only the server changes them.</summary>
    public class PlayerInventory : NetworkBehaviour
    {
        public readonly NetworkVariable<int> StoneCount = new();
        public readonly NetworkVariable<int> WoodCount = new();

        public void ServerAdd(ResourceType type, int amount)
        {
            if (!IsServer) return;

            switch (type)
            {
                case ResourceType.Stone:
                    StoneCount.Value += amount;
                    break;
                case ResourceType.Wood:
                    WoodCount.Value += amount;
                    break;
            }
        }

        public void ServerAddStone(int amount) => ServerAdd(ResourceType.Stone, amount);

        public bool ServerTryConsumeStone(int amount)
        {
            if (!IsServer || StoneCount.Value < amount) return false;

            StoneCount.Value -= amount;
            return true;
        }
    }
}