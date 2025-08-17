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
using FallGuys.Player.Protocol.Client.PlayerLevel;
using FallGuys.Player.Protocol.Client.Wallet;

namespace FallGuysServer.Catapult;

public class AccountDatabase : DbContext
{
    public DbSet<User> Users { get; set; }

    public string DbPath { get; set; }

    public AccountDatabase()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "accounts.db");
        Database.EnsureCreated();
    }

    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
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
    public ProfileDto Profile { get; set; }
    [NotMapped]
    public PlayerLevelDto PrestigeCrowns { get; set; }
    [NotMapped]
    public LoadoutDto Loadout { get; set; }
    [NotMapped]
    public WalletDto Wallet { get; set; }
}
