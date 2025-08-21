using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Chat;
using Domain.Common.Contracts.Creatures;

namespace Domain.Guild;

public class Guild : IBankable
{
    private readonly List<IPlayer> _membersOnline = new();
    private readonly List<IPlayer> _members = new();
    private readonly List<IPlayer> _invitedPlayers = new();
    private readonly Dictionary<ushort, GuildRankInfo> _ranks = new();
    private readonly List<ushort> _guildWarList = new();

    public ushort Id { get; init; }
    public string Name { get; set; }
    public IDictionary<ushort, GuildLevel> GuildLevels { get; set; }
    public ChatChannel Channel { get; set; }
    public string Motd { get; set; } = string.Empty;
    public uint MemberCount { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public ushort OwnerId { get; set; }
    public IPlayer Leader { get; private set; }

    public required IBank Bank { get; init; }
    public ulong BankAmount => Bank?.Amount ?? 0;

    public IReadOnlyList<IPlayer> MembersOnline => _membersOnline.AsReadOnly();
    public IReadOnlyList<IPlayer> Members => _members.AsReadOnly();
    public IReadOnlyDictionary<ushort, GuildRankInfo> Ranks => _ranks.AsReadOnly();
    public IReadOnlyList<ushort> GuildWarList => _guildWarList.AsReadOnly();

    public bool HasMember(IPlayer player)
    {
        return player.GuildId == Id;
    }

    public GuildLevel GetMemberLevel(IPlayer player)
    {
        return GuildLevels is null ? null : GuildLevels.TryGetValue(player.Level, out var level) ? level : null;
    }

    public string InspectionText(IPlayer player)
    {
        if (player.GuildRank == null)
            return $"{player.GenderPronoun} is member of the {Name}.";

        var rankName = player.GuildRank.Name;
        return $"{player.GenderPronoun} is {rankName} of the {Name}.";
    }

    public void AddMember(IPlayer player)
    {
        
        if (player == null)
        {
            return;
        }
        
        
        if (!_membersOnline.Contains(player))
        {
            _membersOnline.Add(player);
            
            // Also add to general members list if not already there
            if (!_members.Contains(player))
            {
                _members.Add(player);
                player.SetGuild(this);
            }
            else
            {
            }
            
            // Remove from invitations if they were invited
            if (_invitedPlayers.Remove(player))
            {
            }
            
            // Update player helpers for all online members
            UpdateMemberHelpers();
            
        }
        else
        {
        }
    }

    public bool RemoveMember(IPlayer player)
    {
        
        if (player == null)
        {
            return false;
        }
        
        
        bool wasRemoved = false;
        
        // Remove from online members list
        if (_membersOnline.Remove(player))
        {
            wasRemoved = true;
        }
        
        // Remove from all members list
        if (_members.Remove(player))
        {
            wasRemoved = true;
        }
        
        if (wasRemoved)
        {
            // Force exit from guild channel BEFORE removing guild membership
            // This ensures the guild chat window is properly closed on the client
            if (Channel != null && player.Channels.PrivateChannels?.Contains(Channel) == true)
            {
                player.Channels.ExitChannel(Channel);
            }
            
            player.SetGuild(null);
            
            // Update player helpers for all remaining online members
            UpdateMemberHelpers();
            
        }
        else
        {
        }
        
        return wasRemoved;
    }

    public GuildRankInfo GetRankById(ushort rankId)
    {
        _ranks.TryGetValue(rankId, out var rank);
        return rank;
    }

    public GuildRankInfo GetRankByLevel(byte level)
    {
        return _ranks.Values.FirstOrDefault(r => r.Level == level);
    }

    public GuildRankInfo GetRankByName(string name)
    {
        return _ranks.Values.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public void AddRank(ushort rankId, string rankName, byte level)
    {
        var rank = new GuildRankInfo
        {
            Id = rankId,
            Name = rankName,
            Level = level
        };
        _ranks[rankId] = rank;
    }

    public bool IsGuildMate(IPlayer otherPlayer)
    {
        return otherPlayer?.GuildId == Id;
    }

    public bool IsInWar(IPlayer otherPlayer)
    {
        if (otherPlayer?.GuildId == 0) return false;
        return _guildWarList.Contains(otherPlayer.GuildId) && 
               IsPlayerInWarList(otherPlayer, Id);
    }

    public void AddWarGuild(ushort guildId)
    {
        if (!_guildWarList.Contains(guildId))
        {
            _guildWarList.Add(guildId);
        }
    }

    public void RemoveWarGuild(ushort guildId)
    {
        _guildWarList.Remove(guildId);
    }

    public void SetLeader(IPlayer player)
    {
        if (player == null) 
        {
            return;
        }
        
        Leader = player;
        OwnerId = (ushort)player.Id;
        
        // Add player to guild if not already a member
        if (!HasMember(player))
        {
            AddMember(player);
            _members.Add(player);
        }
        else
        {
        }
        
        // Set player's guild
        player.SetGuild(this);
        
        // Set player's guild rank to Leader (level 3)
        var leaderRank = GetRankByLevel(3); // Leader rank
        
        if (leaderRank != null)
        {
            player.GuildRank = leaderRank;
        }
        else
        {
        }
    }

    public bool InvitePlayer(IPlayer player)
    {
        if (player == null || HasMember(player) || _invitedPlayers.Contains(player))
            return false;
            
        _invitedPlayers.Add(player);
        return true;
    }

    public bool HasInvitation(IPlayer player)
    {
        return player != null && _invitedPlayers.Contains(player);
    }

    public bool RevokeInvitation(IPlayer player)
    {
        return player != null && _invitedPlayers.Remove(player);
    }

    public bool PromoteMember(IPlayer player, int newLevel)
    {
        
        if (player == null)
        {
            return false;
        }
        
        if (!HasMember(player))
        {
            return false;
        }
        
        if (newLevel < 1 || newLevel > 3)
        {
            return false;
        }
            
        // Cannot promote to leader level (that's transfer leadership)
        if (newLevel == 3)
        {
            return false;
        }
        
        
        // Get the new rank
        var newRank = GetRankByLevel((byte)newLevel);
        if (newRank == null)
        {
            return false;
        }
        
        
        // Update player's guild rank
        player.GuildRank = newRank;
        return true;
    }

    public bool DemoteMember(IPlayer player, int newLevel)
    {
        if (player == null || !HasMember(player) || newLevel < 1 || newLevel > 3)
            return false;
            
        // Cannot demote the leader
        if (player.GuildRank?.Level == 3)
            return false;
            
        // Get the new rank
        var newRank = GetRankByLevel((byte)newLevel);
        if (newRank == null)
            return false;
            
        // Update player's guild rank
        player.GuildRank = newRank;
        return true;
    }

    public bool TransferLeadership(IPlayer currentLeader, IPlayer newLeader)
    {
        
        if (currentLeader == null || newLeader == null)
        {
            return false;
        }
        
        if (!HasMember(currentLeader) || !HasMember(newLeader))
        {
            return false;
        }
        
        if (currentLeader.GuildRank?.Level != 3)
        {
            return false;
        }
        
        if (newLeader.GuildRank?.Level < 1)
        {
            return false;
        }
        
        // Get ranks
        var leaderRank = GetRankByLevel(3);
        var viceLeaderRank = GetRankByLevel(2);
        
        if (leaderRank == null || viceLeaderRank == null)
        {
            return false;
        }
        
        // Transfer leadership
        currentLeader.GuildRank = viceLeaderRank;
        newLeader.GuildRank = leaderRank;
        
        return true;
    }

    public bool Disband()
    {
        
        try
        {
            // Remove all members from guild first
            
            // Remove all online members first (includes channel exit)
            foreach (var memberOnline in _membersOnline.ToList())
            {
                var removed = RemoveMember(memberOnline); // This handles channel exit and guild removal
            }
            
            // Remove any remaining offline members
            foreach (var member in _members.ToList())
            {
                member.SetGuild(null);
                _members.Remove(member);
            }
            
            // Clear all collections
            _members.Clear();
            _membersOnline.Clear();
            _invitedPlayers.Clear();
            _ranks.Clear();
            
            // Close guild channel if it exists
            if (Channel != null)
            {
                // Remove all users from the channel
                foreach (var user in Channel.Users.ToList())
                {
                    // Find the player and exit them from the channel
                    var channelPlayer = user.Player;
                    if (channelPlayer != null)
                    {
                        channelPlayer.Channels.ExitChannel(Channel);
                    }
                }
                Channel = null;
            }
            
            // Clear leader reference
            Leader = null;
            OwnerId = 0;
            
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private void UpdateMemberHelpers()
    {
        // TODO: Implement player helper updates when available in the domain
        // This would update visibility/helpers for all guild members
    }

    private static bool IsPlayerInWarList(IPlayer player, ushort guildId)
    {
        // TODO: This should check if the player's guild war list contains this guild ID
        // For now, we assume the reciprocal relationship exists
        return true;
    }
}

public class GuildLevel : IEquatable<GuildLevel>
{
    private string levelName;

    public GuildLevel(GuildRank level = GuildRank.Member, string levelName = null)
    {
        Level = level;
        LevelName = levelName;
    }

    public ushort Id { get; init; }

    public string LevelName
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(levelName)) return levelName;
            return Level switch
            {
                GuildRank.Leader => "Leader",
                GuildRank.ViceLeader => "Vice-Leader",
                _ => "Member"
            };
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            levelName = value;
        }
    }

    public GuildRank Level { get; }

    public bool Equals(GuildLevel other)
    {
        return other.Id == Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }
}