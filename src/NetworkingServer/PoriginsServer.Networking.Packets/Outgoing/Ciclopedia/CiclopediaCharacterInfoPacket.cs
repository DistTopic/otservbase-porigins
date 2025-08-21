using System;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Ciclopedia;

/// <summary>
/// Ciclopedia character information packet based on Canary implementation
/// </summary>
public class CiclopediaCharacterInfoPacket : OutgoingPacket
{
    private readonly CiclopediaCharacterInfoType infoType;
    private readonly byte errorCode;
    private readonly object data;

    public CiclopediaCharacterInfoPacket(CiclopediaCharacterInfoType infoType, byte errorCode = 0, object data = null)
    {
        this.infoType = infoType;
        this.errorCode = errorCode;
        this.data = data;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.CiclopediaCharacterInfo); // 0xDA
        message.AddByte((byte)infoType);
        
        if (errorCode > 0)
        {
            message.AddByte(errorCode);
            return; // No data when there's an error
        }
        
        // Add specific data based on info type
        switch (infoType)
        {
            case CiclopediaCharacterInfoType.BaseInformation:
                WriteBaseInformation(message);
                break;
            case CiclopediaCharacterInfoType.GeneralStats:
                WriteGeneralStats(message);
                break;
            case CiclopediaCharacterInfoType.RecentDeaths:
                WriteRecentDeaths(message);
                break;
            case CiclopediaCharacterInfoType.RecentPvPKills:
                WriteRecentPvPKills(message);
                break;
            case CiclopediaCharacterInfoType.Achievements:
                WriteAchievements(message);
                break;
            case CiclopediaCharacterInfoType.ItemSummary:
                WriteItemSummary(message);
                break;
            case CiclopediaCharacterInfoType.OutfitsMounts:
                WriteOutfitsMounts(message);
                break;
            case CiclopediaCharacterInfoType.StoreSummary:
                WriteStoreSummary(message);
                break;
            case CiclopediaCharacterInfoType.Inspection:
                WriteInspection(message);
                break;
            case CiclopediaCharacterInfoType.Badges:
                WriteBadges(message);
                break;
            case CiclopediaCharacterInfoType.Titles:
                WriteTitles(message);
                break;
            default:
                message.AddByte(0x01); // Error code for unsupported type
                break;
        }
    }

    private void WriteBaseInformation(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterBaseInformation
        // This would contain character basic info like name, vocation, level, etc.
        message.AddByte(0x00); // Success
        // TODO: Add actual character data
    }

    private void WriteGeneralStats(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterGeneralStats
        message.AddByte(0x00); // Success
        // TODO: Add general stats data
    }

    private void WriteRecentDeaths(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterRecentDeaths
        message.AddByte(0x00); // Success
        message.AddUInt16(0); // Page
        message.AddUInt16(0); // Total pages
        message.AddUInt16(0); // Entries count
        // TODO: Add death entries
    }

    private void WriteRecentPvPKills(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterRecentPvPKills
        message.AddByte(0x00); // Success
        message.AddUInt16(0); // Page
        message.AddUInt16(0); // Total pages
        message.AddUInt16(0); // Entries count
        // TODO: Add PvP kill entries
    }

    private void WriteAchievements(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterAchievements
        message.AddByte(0x00); // Success
        message.AddUInt16(0); // Secrets unlocked
        message.AddUInt16(0); // Achievements count
        // TODO: Add achievements data
    }

    private void WriteItemSummary(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterItemSummary
        message.AddByte(0x00); // Success
        // TODO: Add item summary data
    }

    private void WriteOutfitsMounts(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterOutfitsMounts
        message.AddByte(0x00); // Success
        // TODO: Add outfits and mounts data
    }

    private void WriteStoreSummary(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterStoreSummary
        message.AddByte(0x00); // Success
        // TODO: Add store summary data
    }

    private void WriteInspection(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterInspection
        message.AddByte(0x00); // Success
        // TODO: Add inspection data
    }

    private void WriteBadges(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterBadges
        message.AddByte(0x00); // Success
        // TODO: Add badges data
    }

    private void WriteTitles(INetworkMessage message)
    {
        // Implementation based on Canary's sendCyclopediaCharacterTitles
        message.AddByte(0x00); // Success
        // TODO: Add titles data
    }
}

/// <summary>
/// Ciclopedia character information types based on Canary implementation
/// </summary>
public enum CiclopediaCharacterInfoType : byte
{
    BaseInformation = 0,
    GeneralStats = 1,
    RecentDeaths = 2,
    RecentPvPKills = 3,
    Achievements = 4,
    ItemSummary = 5,
    OutfitsMounts = 6,
    StoreSummary = 7,
    Inspection = 8,
    Badges = 9,
    Titles = 10
}
