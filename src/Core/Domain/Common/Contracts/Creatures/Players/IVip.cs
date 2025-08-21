namespace Domain.Common.Contracts.Creatures.Players;

public interface IVip
{
    HashSet<uint> VipList { get; set; }
    void LoadVipList(IEnumerable<(uint, string)> vips);
    bool AddToVip(IPlayer player);
    bool AddToVip(uint playerId, string playerName);  // Added method for loading VIPs with names
    bool RemoveFromVip(uint playerId);
    bool HasInVipList(uint playerId);
    event AddToVipList OnAddedToVipList;
    event PlayerLoadVipList OnLoadedVipList;
    event RemoveFromVipList OnRemovedFromVipList;
}