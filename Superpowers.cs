
using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Menu;

namespace SUPERPOWERS;

public class Superpowers : BasePlugin
{
    public override string ModuleName => "CS2 SUPERPOWERS";
    public override string ModuleVersion => "0.3.0";
    public override string ModuleAuthor => "SUPERPOWERS";
    public override string ModuleDescription => "Superpowers Game Mode";

    private readonly Dictionary<int, string> chosenPowers = new();
    private readonly Dictionary<int, DateTime> cooldowns = new();

    private const int LightningDamage = 30;
    private const float LightningRange = 700f;
    private const int CooldownSeconds = 10;

    private readonly (string Name, string Description)[] powers =
    {
        ("LIGHTNING", "Blyskawice"),
        ("FIRE", "Ogień"),
        ("ICE", "Zamrażanie"),
        ("SPEED", "Szybkość"),
        ("INVISIBILITY", "Niewidzialność"),
        ("TELEPORT", "Teleportacja"),
        ("TELEKINESIS", "Telekineza"),
        ("HEALING", "Leczenie")
    };

    public override void Load(bool hotReload)
    {
        RegisterEventHandler<EventRoundStart>((gameEvent, info) =>
        {
            chosenPowers.Clear();
            cooldowns.Clear();

            Server.NextFrame(() =>
            {
                foreach (var player in Utilities.GetPlayers())
                {
                    if (player.IsValid)
                        OpenPowerMenu(player);
                }
            });

            return HookResult.Continue;
        });

        RegisterListener<Listeners.OnPlayerButtonsChanged>(
            (player, pressed, released) =>
            {
                if ((pressed & PlayerButtons.Use) != 0)
                    ActivatePower(player);
            });

        Console.WriteLine("[SUPERPOWERS] Version 0.3.0 loaded!");
    }

    private void OpenPowerMenu(CCSPlayerController player)
    {
        var randomPowers = powers
            .OrderBy(x => Random.Shared.Next())
            .Take(3)
            .ToList();

        var menu = new CenterHtmlMenu(
            "CS2 SUPERPOWERS - WYBIERZ MOC", this);

        foreach (var power in randomPowers)
        {
            menu.AddMenuOption(
                $"{power.Name} - {power.Description}",
                (controller, option) =>
                {
                    SelectPower(controller, power.Name);
                });
        }

        menu.Open(player);

        player.PrintToChat(
            " \x04[SUPERPOWERS]\x01 Wybierz swoją moc!");
    }

    private void SelectPower(CCSPlayerController player, string powerName)
    {
        if (!player.IsValid)
            return;

        if (chosenPowers.ContainsKey(player.Slot))
            return;

        chosenPowers[player.Slot] = powerName;

        MenuManager.CloseActiveMenu(player);

        player.PrintToChat(
            $" \x04[SUPERPOWERS]\x01 Wybrano: \x06{powerName}");

        player.PrintToChat(
            " \x04[SUPERPOWERS]\x01 Naciśnij E, aby użyć swojej mocy!");
    }

    private void ActivatePower(CCSPlayerController player)
    {
        if (!player.IsValid || !player.PlayerPawn.IsValid)
            return;

        if (!chosenPowers.TryGetValue(player.Slot, out string? power))
            return;

        if (power == "LIGHTNING")
            UseLightning(player);
    }

    private void UseLightning(CCSPlayerController player)
    {
        if (cooldowns.TryGetValue(player.Slot, out DateTime nextUse)
            && DateTime.UtcNow < nextUse)
        {
            int remaining = Math.Max(
                1, (int)Math.Ceiling(
                    (nextUse - DateTime.UtcNow).TotalSeconds));

            player.PrintToChat(
                $" \x04[LIGHTNING]\x01 Odczekaj {remaining}s!");
            return;
        }

        var attackerPawn = player.PlayerPawn.Value;

        if (attackerPawn == null || attackerPawn.AbsOrigin == null)
            return;

        var origin = attackerPawn.AbsOrigin;

        var target = Utilities.GetPlayers()
            .Where(p => p.IsValid
                && p.Slot != player.Slot
                && p.TeamNum != player.TeamNum
                && p.PlayerPawn.IsValid
                && p.PlayerPawn.Value!.Health > 0)
            .Select(p => new
            {
                Player = p,
                Pawn = p.PlayerPawn.Value!,
                Position = p.PlayerPawn.Value!.AbsOrigin
            })
            .Where(x => x.Position != null)
            .Select(x => new
            {
                x.Player,
                x.Pawn,
                Distance = Math.Sqrt(
                    Math.Pow(x.Position!.X - origin.X, 2) +
                    Math.Pow(x.Position.Y - origin.Y, 2) +
                    Math.Pow(x.Position.Z - origin.Z, 2))
            })
            .Where(x => x.Distance <= LightningRange)
            .OrderBy(x => x.Distance)
            .FirstOrDefault();

        if (target == null)
        {
            player.PrintToChat(
                " \x04[LIGHTNING]\x01 Brak przeciwnika w zasięgu!");
            return;
        }

        cooldowns[player.Slot] =
            DateTime.UtcNow.AddSeconds(CooldownSeconds);

        target.Pawn.Health = Math.Max(
            1, target.Pawn.Health - LightningDamage);

        Utilities.SetStateChanged(
            target.Pawn, "CBaseEntity", "m_iHealth");

        player.PrintToChat(
            $" \x04[LIGHTNING]\x01 Trafiono {target.Player.PlayerName}!");

        target.Player.PrintToChat(
            " \x02[LIGHTNING]\x01 Zostałeś trafiony błyskawicą!");

        Console.WriteLine(
            $"[SUPERPOWERS] Lightning: {player.PlayerName} -> {target.Player.PlayerName}");
    }
}
