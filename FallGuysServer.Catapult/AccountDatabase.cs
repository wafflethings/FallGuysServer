using Microsoft.EntityFrameworkCore;
using FallGuys.Player;
// oh god i'm not ready for the amount of these i'm gonna have to add
using FallGuys.Player.Protocol;
using FallGuys.Player.Protocol.Client.Cosmetics;
using FallGuys.Player.Protocol.Client.Profile;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using FallGuys.Player.Protocol.Client.PlayerLevel;
using FallGuys.Player.Protocol.Client.Wallet;

namespace FallGuysServer.Catapult;

public class AccountDatabase : DbContext
{
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }

    public string DbPath { get; set; }

    public AccountDatabase()
    {
        DbPath = Path.Join(Environment.CurrentDirectory, "accounts.db");
        Database.EnsureCreatedAsync();
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");
}

[PrimaryKey("KeycardId")]
public class User
{
    [Key]
    public int KeycardId { get; set; }
    public string AccountType { get; set; }
    public string Token { get; set; }
    [NotMapped]
    public ProfileDto Profile
    {
        get
        {
            if (string.IsNullOrEmpty(ProfileJson))
            {
                return new ProfileDto();
            }

            return JsonSerializer.Deserialize<ProfileDto>(ProfileJson, new JsonSerializerOptions());
        }
        set
        {
            ProfileJson = value == null
                ? null
                : JsonSerializer.Serialize(value, new JsonSerializerOptions());
        }
    }
    [NotMapped]
    public PlayerLevelDto PrestigeCrowns
    {
        get
        {
            if (string.IsNullOrEmpty(PlayerLevelJson))
            {
                return new PlayerLevelDto();
            }

            return JsonSerializer.Deserialize<PlayerLevelDto>(PlayerLevelJson, new JsonSerializerOptions());
        }
        set
        {
            PlayerLevelJson = value == null
                ? null
                : JsonSerializer.Serialize(value, new JsonSerializerOptions());
        }
    }

    [NotMapped]
    public LoadoutDto Loadout
    {
        get
        {
            if (string.IsNullOrEmpty(LoadoutJson))
            {
                return new LoadoutDto();
            }

            return JsonSerializer.Deserialize<LoadoutDto>(LoadoutJson, new JsonSerializerOptions());
        }
        set
        {
            LoadoutJson = value == null
                ? null
                : JsonSerializer.Serialize(value, new JsonSerializerOptions());
        }
    }
    [NotMapped]
    public WalletDto Wallet
    {
        get
        {
            if (string.IsNullOrEmpty(WalletJson))
            {
                return new WalletDto();
            }

            return JsonSerializer.Deserialize<WalletDto>(WalletJson, new JsonSerializerOptions());
        }
        set
        {
            WalletJson = value == null
                ? null
                : JsonSerializer.Serialize(value, new JsonSerializerOptions());
        }
    }
    [NotMapped]
    public CosmeticsCollectionDto CosmeticsCollection
    {
        get
        {
            if (string.IsNullOrEmpty(CosmeticsCollectionJson))
            {
                return new CosmeticsCollectionDto();
            }

            return JsonSerializer.Deserialize<CosmeticsCollectionDto>(CosmeticsCollectionJson, new JsonSerializerOptions());
        }
        set
        {
            CosmeticsCollectionJson = value == null
                ? null
                : JsonSerializer.Serialize(value, new JsonSerializerOptions());
        }
    }
    
    public string LoadoutJson { get; set; }
    public string PlayerLevelJson { get; set; }
    public string WalletJson { get; set; }
    public string ProfileJson { get; set; }
    public string CosmeticsCollectionJson { get; set; }
}
