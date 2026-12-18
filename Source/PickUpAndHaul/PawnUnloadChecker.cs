namespace PickUpAndHaul;
public class PawnUnloadChecker
{
	public static void CheckIfPawnShouldUnloadInventory(Pawn pawn, bool forced = false)
	{
		var job = JobMaker.MakeJob(PickUpAndHaulJobDefOf.UnloadYourHauledInventory, pawn);
		var itemsTakenToInventory = pawn?.GetComp<CompHauledToInventory>();

		if (itemsTakenToInventory == null)
		{
			return;
		}

		var carriedThing = itemsTakenToInventory.GetHashSet();

		if (pawn.Faction != Faction.OfPlayerSilentFail || !Settings.IsAllowedRace(pawn.RaceProps)
			|| carriedThing == null || carriedThing.Count == 0
			|| pawn.inventory.innerContainer is not { } inventoryContainer || inventoryContainer.Count == 0)
		{
			return;
		}

		// A pawn holding hauled things always unloads: the unload driver's reservations always
		// succeed, so `forced` no longer changes anything. It stays for callers in other mods.
		if (job.TryMakePreToilReservations(pawn, false))
		{
			pawn.jobs.jobQueue.EnqueueFirst(job, JobTag.Misc);
		}
	}
}

[DefOf]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:Naming Styles", Justification = "Has to match defName")]
public static class PickUpAndHaulJobDefOf
{
	public static JobDef UnloadYourHauledInventory;
	public static JobDef HaulToInventory;
}