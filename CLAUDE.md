# Mods.BattletechUCU.SkirmishCoop

SkirmishCoop (owner, 2026-12-10): one of the BattletechUCU mods that together are a piece-by-piece, pick-and-choose replacement for each of the game's multiplayer modes (CampaignCoop, CareerCoop, SkirmishCoop). SkirmishCoop allows everything regular skirmish does, but party members can be assigned to any team.

- Status: skeleton (`src/Main.cs` logs that it loaded, changes nothing). Built, versioned and deployed with the others.
- Built by Mods.BattletechUCU.Shared: the csproj sets `ModName` and imports `..\Mods.BattletechUCU.Shared\build\Mod.targets`; Shared's `src\Common` is compiled in. Party code worth sharing with the co-op mods (Steam invite, seats, colours) belongs in Shared, not copied here. Shared changes need `/crossrepo`.
- Rules shared by every BattletechUCU mod: one name `Mods.BattletechUCU.SkirmishCoop` (repo, folder, DLL, log, namespace); version = UCU release (`TARGET_VERSION.txt`); `dist\` holds only `SkirmishCoop.<UCU release>.zip`; deploys into its own `Mods\` folder; works alone and in any combination (no references, no DependsOn); battle logic deterministic; a patch never stops the game; no Newtonsoft; no hotkeys (mouse only); say "Mech", never "'Mech".
- Kept on UCU's newest release by Shared's nightly UCU watch (`tools\mods.json`).
