using System.Linq;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using HarmonyLib;

namespace PickUpAndHaul.Tests;

public class UnloadTests
{
	static readonly ThingDef[] Defs = Enumerable.Range(0, 6).Select(i => new ThingDef { defName = "Item" + i, stackLimit = 75 }).ToArray();

	static ThingCount FirstUnloadable(Pawn pawn, HashSet<Thing> carried)
		=> (ThingCount)AccessTools.Method(typeof(JobDriver_UnloadYourHauledInventory), "FirstUnloadableThing").Invoke(null, [pawn, carried]);

	static Pawn PawnWith(IEnumerable<Thing> inventory)
	{
		var pawn = new Pawn();
		pawn.inventory = new Pawn_InventoryTracker(pawn);
		foreach (var t in inventory)
		{
			pawn.inventory.innerContainer.innerList.Add(t);
		}
		return pawn;
	}

	// Rules (4b1d68e, 31ea348, f24afbf): picking what to unload never throws, whatever the mix of defs
	// (a def-based sort threw "Failed to compare"); a hauled stack that merged into another inventory
	// stack is found by its def; and a straggler with no held match is returned as-is, which the next
	// toil (PullItemFromInventory) discards. Something is always picked while anything is carried.
	[Property]
	public Property PicksAThingThePawnHolds(byte[] heldDefs, byte[] mergedDefs)
	{
		var held = heldDefs.Select((d, i) => new Thing { def = Defs[d % Defs.Length], stackCount = 1 + i, thingIDNumber = i + 1 }).ToList();
		var merged = mergedDefs.Select((d, i) => new Thing { def = Defs[d % Defs.Length], stackCount = 1, thingIDNumber = 1000 + i }).ToList();
		var pawn = PawnWith(held);
		var carried = new HashSet<Thing>(held.Concat(merged));
		var firstDef = carried.Select(t => t.def.defName).DefaultIfEmpty().Min(StringComparer.Ordinal);

		var result = FirstUnloadable(pawn, carried);

		var t = result.Thing;
		var ok = carried.Count == 0 && held.Count == 0 && merged.Count == 0
			? t is null
			: t is not null && result.Count == t.stackCount
				&& (held.Contains(t) || (!held.Any(h => h.def == t.def) && t.def.defName == firstDef))
				&& (!held.Contains(t) || t.def.defName == firstDef || merged.Any(m => m.def.defName == firstDef));
		return ok.Label($"result={t?.def.defName}#{t?.thingIDNumber} first={firstDef} held={held.Count} merged={merged.Count}");
	}
}

public class SettingsTests
{
	// Rule (c417d8d, b7aab6c, e13bcb9): humanlike pawns may always use the mod; the animal and
	// mechanoid toggles only ever add races, never remove humanlikes.
	[Property]
	public bool HumanlikesAlwaysAllowed(bool animals, bool mechs)
	{
		var props = new RaceProperties { intelligence = Intelligence.Humanlike };
		AccessTools.Field(typeof(Settings), "_allowAnimals").SetValue(null, animals);
		AccessTools.Field(typeof(Settings), "_allowMechanoids").SetValue(null, mechs);
		try { return Settings.IsAllowedRace(props); }
		finally
		{
			AccessTools.Field(typeof(Settings), "_allowAnimals").SetValue(null, true);
			AccessTools.Field(typeof(Settings), "_allowMechanoids").SetValue(null, true);
		}
	}
}
