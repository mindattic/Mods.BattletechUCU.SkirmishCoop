using System;
using System.IO;
using System.Reflection;
using Mods.BattletechUCU.Shared;

namespace Mods.BattletechUCU.SkirmishCoop
{
    /// <summary>
    /// ModTek entry point (mod.json DLLEntryPoint). SkirmishCoop (docs\design.md): skirmish played as in the game, with the
    /// party's members assigned to any team. Phase 1: all players on one team against the AI, by UCU's own co-op battle
    /// launch; this mod only switches it on (ModFlags.SkirmishCoop) for Shared's SkirmishGatePatch.
    /// </summary>
    public static class Main
    {
        public static void Init(string modDirectory, string settingsJson)
        {
            Log.Open(Path.Combine(modDirectory, "Mods.BattletechUCU.SkirmishCoop.log"));
            ShopAmmo.Install();
            var a = (AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(typeof(Main).Assembly, typeof(AssemblyInformationalVersionAttribute));
            // Phase 1 (docs\design.md): a skirmish the host starts while their party is connected becomes UCU's co-op
            // battle. The co-op core (CampaignCoop / CareerCoop) gathers the party and checks this flag (SkirmishGatePatch).
            ModFlags.Set(ModFlags.SkirmishCoop);
            try { SkirmishMenuLabel.Install(new HarmonyLib.Harmony("mindattic.Mods.BattletechUCU.SkirmishCoop")); }
            catch (Exception e) { Log.Error("skirmish menu: patch failed; MULTIPLAYER keeps its name", e); }
            Log.Info("Mods.BattletechUCU.SkirmishCoop loaded v" + (a?.InformationalVersion ?? "?") + ": phase 1, a skirmish started with your party connected is co-op"
                     + " (the party is gathered by CampaignCoop or CareerCoop)");
        }
    }
}
