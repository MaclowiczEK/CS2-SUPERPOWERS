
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
    public override string ModuleVersion => "0.2.0";
    public override string ModuleAuthor => "SUPERPOWERS";
    public override string ModuleDescription => "Custom Superpowers Game Mode";

    private readonly Dictionary<int, string> _chosenPowers = new();

    private readonly (string Name, string Description)[] _powers =
    {
        ("⚡ LIGHTNING", "Blyskawice"),
        ("🔥 FIRE", "Ogień"),
        ("❄️ ICE", "Zamrażanie"),
        ("💨 SPEED", "Szybkość"),
        ("👻 INVISIBILITY", "Niewidzialność"),
        ("🌀 TELEPORT", "Teleportacja"),
        ("🧲 TELEKINESIS", "Telekineza"),
        ("❤️ HEALING", "Leczenie")
    };

    public override void Load(bool hotReload)
    {
        RegisterEventHandler<EventRoundStart>((gameEvent, info) =>
        {
            _chosenPowers.Clear();

            Server.NextFrame(() =>
            {
                foreach (var player in Utilities.GetPlayers())
                {
                    if (!player.IsValid)
                        continue;

                    OpenPowerMenu(player);
                }
            });

            return HookResult.Continue;
        });

        Console.WriteLine("[SUPERPOWERS] Power selection system loaded!");
    }

    private void OpenPowerMenu(CCSPlayerController player)
    {
        var randomPowers = _powers
            .OrderBy(x => Random.Shared.Next())
            .Take(3)
            .ToList();

        var menu = new CenterHtmlMenu("⚡ CS2 SUPERPOWERS - WYBIERZ MOC", this);

        foreach (var power in randomPowers)
        {
            menu.AddMenuOption(
                $"{power.Name} - {power.Description}",
                (controller, option) =>
                {
                    SelectPower(controller, power.Name);
                }
            );
        }

        menu.Open(player);

        player.PrintToChat(
            " \x04[SUPERPOWERS]\x01 Wybierz jedną z trzech dostępnych mocy!"
        );
    }

    private void SelectPower(CCSPlayerController player, string powerName)
    {
        if (!player.IsValid)
            return;

        if (_chosenPowers.ContainsKey(player.Slot))
        {
            player.PrintToChat(
                " \x04[SUPERPOWERS]\x01 Masz już wybraną moc na tę rundę!"
            );
            return;
        }

        _chosenPowers[player.Slot] = powerName;

        MenuManager.CloseActiveMenu(player);

        player.PrintToChat(
            $" \x04[SUPERPOWERS]\x01 Wybrałeś moc: \x06{powerName}"
        );

        Console.WriteLine(
            $"[SUPERPOWERS] {player.PlayerName} selected {powerName}"
        );
    }
}
