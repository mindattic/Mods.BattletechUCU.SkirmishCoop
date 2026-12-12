# Mods.BattletechUCU.SkirmishCoop

> **Archived (2026-12-11):** CampaignCoop, CareerCoop and SkirmishCoop are now one mod, **[Mods.BattletechUCU.SeamlessCoop](https://github.com/mindattic/Mods.BattletechUCU.SeamlessCoop)**. Install it instead and delete the `Mods.BattletechUCU.SkirmishCoop` folder from `BATTLETECH-UCU\Mods`.

**Skirmish for your co-op party** in [BATTLETECH UCU](https://github.com/BATTLETECH-Unofficial-Community-Update/BattleTech-UCU). With your friends connected, the skirmish the host starts is a co-op battle: the whole party against the AI.

One of the BattletechUCU mods (CampaignCoop, CareerCoop, SkirmishCoop, BattleLog, Weapons, BattleMechs), each working alone or in any combination. Built on [Mods.BattletechUCU.Shared](https://github.com/mindattic/Mods.BattletechUCU.Shared).

## Requirements
- BATTLETECH UCU 2.4.6-5B with Mod support (ModTek).
- **CampaignCoop or CareerCoop**: they gather the party. SkirmishCoop has no party of its own.
- Every player installs the same BattletechUCU mods (the guest's game names any difference when they join).

## Install
Unzip `dist/Mods.BattletechUCU.SkirmishCoop.2.4.6-5B.zip` into `BATTLETECH-UCU\Mods\`, or run `build.ps1` (it clones Shared beside this folder if missing).

## Play
1. Host: load a Campaign or Career save and invite your friends with Steam's Invite to Game.
2. Quit to the main menu. The party stays connected.
3. Main menu > SKIRMISH, pick the map and lances, launch. Every friend is pulled into the battle with you.

Without SkirmishCoop, Skirmish plays as in the game: the host plays alone.

## PVP\COOP and teams
- The Skirmish menu's multiplayer button reads **PVP\COOP**. It is UCU's own one-against-one skirmish, unchanged.
- **COOP > PLAYERS > TEAMS**: the host puts each seat on Team 1 or Team 2, and every player sees the plan. It is not yet used in battle: a party skirmish starts as the whole party against the AI. Team battles are the next phases.

Design, what UCU has today and the phases: [docs/design.md](docs/design.md).

## NexusMods

The NexusMods page is in [`nexus/`](nexus/): `summary.txt` (the short summary) and `description.bbcode` (the page). Requirement: BATTLETECH UCU 2.4.6-5B with Mod support.
