# Pick Up And Haul

Pick Up And Haul is a RimWorld mod: colonists gather items into their inventory, then haul them all to a stockpile in one trip. This repo is a maintained fork of [Mehni/PickUpAndHaul](https://github.com/Mehni/PickUpAndHaul) ([Workshop 1279012058](https://steamcommunity.com/sharedfiles/filedetails/?id=1279012058)). We first catch up with upstream, then maintain it ourselves for the current game version and publish it on the Steam Workshop.

If a `../AGENTS.md` exists (a maintainer's local rules for their `Mods` folder), read it first. It may add machine-specific paths and tools. This file covers what is specific to this mod and must make sense to any contributor on any machine.

## What makes this mod special?

These are the things we can never compromise on.

### 1. Hauling that just works

Players install this and forget it. Pawns should pick up, carry and unload in ways that look smart and never get stuck, drop things in odd places, or lose items. A hauling bug costs the player more than a missing feature does.

### 2. Safe in any save, any mod list

It is safe to add to or remove from an existing save. It runs alongside large mod lists. It must keep working with these, tested together:

- Harmony (required dependency)
- Combat Extended (bulk, mass and backpacks)
- Allow Tool (Haul Urgently)
- Multiplayer (deterministic simulation)
- RimHUD and Smarter Construction (common companions)

Multiplayer needs determinism: randomness uses the game's `Rand`, never `System.Random`, and game-state changes go through Multiplayer's sync API when they come from UI input.

### 3. Light on performance

Hauling runs every tick for every colonist. Work-giver scans and Harmony patches on hot paths must stay cheap. Measure before and after when touching them.

### 4. Ready for public release

Everything committed here ships to strangers or is read by them. No personal paths, names, machine details or private mod lists in committed files. Credit upstream authors and translators; keep the MIT license and attribution.

## A note from the maintainers

We like ambitious ideas, simple systems, and software that feels obvious. Do not preserve complexity just because it already exists. Do not introduce machinery because it looks architecturally impressive. Understand the real constraint, then fight for the smallest model that makes the correct behavior unsurprising.

Channel both "measure twice, cut once" and "yagni". Fight scope creep. Try to honor the dev's intent in both a minimal and realistic fashion.

The rest of this document is meant to help you navigate the codebase and make changes effectively. Think of these instructions less as "hard rules", more as "good defaults". The developer's preferences should be able to override anything here.

Of note: many contributions come from agents controlled remotely (for example through T3 Code). Be careful about killing processes, closing the game, or touching data that may belong to the contributor's running session or game.

## A small glossary

- **you** means the agent reading this file. **we, maintainers** mean the people running this fork. **player** means someone playing the mod.
- **upstream** means `Mehni/PickUpAndHaul`, the `upstream` git remote. **origin** is our fork.
- **game folder** means the RimWorld install. **player-data folder** means RimWorld's save, config and log folder (`Player.log`, `ModsConfig.xml`, saves).
- **haul-to-inventory** means `JobDriver_HaulToInventory`: picking things up into inventory. **unload** means `JobDriver_UnloadYourHauledInventory`: dropping them at storage.
- **CompHauledToInventory** tracks what a pawn picked up so it can unload it later, as opposed to things the player told it to carry.

## The three ways to hurt yourself

1. **Writing to the game or player-data folder.** They hold the player's real install, mod list and saves. Read them; never write to them unless the developer asks.
2. **Breaking existing saves.** Renaming or removing a saved class, comp, Def or `Scribe` key breaks saves made with older versions. Keep old names loadable, or add a migration.
3. **Shipping dev files.** The Workshop upload must contain only mod files. Never ship `Source/`, `.git/`, agent files (`AGENTS.md`, `CLAUDE.md`, harness folders) or local tool config.

## Upstream sync

- `git fetch upstream`, then merge `upstream/master` into a branch and open a PR. Do not rewrite our history.
- Before porting, check what upstream changed since our last sync: `git log master..upstream/master`.
- When our version diverges, prefer fixes that upstream could also take.

## Public release

These still point at upstream and must change before our first Workshop upload. Ask the developer before changing them:

- `About/About.xml`: `packageId` (`Mehni.PickUpAndHaul`), `author`, `url`, `supportedVersions`, credits.
- `About/PublishedFileId.txt`: upstream's Workshop ID. Delete it so the first upload creates our own item.
- `_PublisherPlus.xml`: upstream's publish exclusions, with their absolute paths.

A new `packageId` is a new mod to RimWorld: say so in the description, and do not depend on players migrating saves automatically.

## Verifying

- Target the game version installed on your machine (`Version.txt` in the game folder). Check Def fields and C# signatures against the real game, not memory or forum posts; they often describe older versions.
- Build: `Source/PickUpAndHaul.sln`. The project currently targets 1.6 through the `Krafs.Rimworld.Ref` package and writes to `1.6/Assemblies/`. Porting to the current version means adding a version folder (for example `1.7/`) and pointing the build at it. Close the game first; it locks the DLLs.
- In game: load with the compatibility mods above, give a colonist a haul job and confirm pickup, unload, and a clean `Player.log` (no red errors or Harmony failures from this mod).
- Say plainly what you could not check.

If your harness has the optional RimWorld MCP tools (`rimworldforge` for Defs and logs, `decompiler` for game C#, `gabs` for driving a live game), use them for the checks above.

## Pull requests

- Never commit, push or make a PR unless the developer asks.
- PRs go to our fork (`origin`), never to upstream. GitHub defaults a fork's PRs to the parent repo, so set the base repo explicitly (`gh repo set-default` to the fork, or `--repo`).
- Conventional commit titles, plain language: `fix(unload): pawns no longer drop meds in the field`.
- Body: the problem in a sentence or two, then how you fixed it. In Verification, list your proof: build, in-game test, clean `Player.log`. End with the model and harness that did the work.
- Behavior a player can see needs in-game screenshots; motion or timing needs a short video. Upload PR evidence to GitHub; never commit it.
- One request is one PR. Split only when asked.

## Where things live

- `About/`: `About.xml` (name, packageId, versions, dependencies), preview image, Workshop ID.
- `1.0/` … `1.6/`: per-version `Assemblies/`. RimWorld loads the folder for the running version.
- `Defs/`, `Patches/`, `Languages/`: shared across versions.
- `Source/PickUpAndHaul/`: the mod's C#. `HarmonyPatches.cs` holds the patches; `WorkGiver_HaulToInventory.cs` decides what to pick up.
- `Source/IHoldMultipleThings/`: a small shared interface other mods use to expose multi-item containers.
