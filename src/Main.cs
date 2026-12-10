using System;
using System.IO;
using System.Reflection;
using Mods.BattletechUCU.Shared;

namespace Mods.BattletechUCU.SkirmishCoop
{
    /// <summary>
    /// ModTek entry point (mod.json DLLEntryPoint). SkirmishCoop is planned: skirmish played as in the game, with the
    /// party's members assigned to any team. This release only loads, so it is built, versioned and deployed with the
    /// other BattletechUCU mods; it changes nothing in the game yet.
    /// </summary>
    public static class Main
    {
        public static void Init(string modDirectory, string settingsJson)
        {
            Log.Open(Path.Combine(modDirectory, "Mods.BattletechUCU.SkirmishCoop.log"));
            var a = (AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(typeof(Main).Assembly, typeof(AssemblyInformationalVersionAttribute));
            Log.Info("Mods.BattletechUCU.SkirmishCoop loaded v" + (a?.InformationalVersion ?? "?") + ": nothing changed yet (planned)");
        }
    }
}
