using System.Linq;

namespace PickUpAndHaul;
public class HoldMultipleThings_Support
{
	public static bool CapacityAt(Thing thing, IntVec3 storeCell, Map map, out int capacity)
	{
		capacity = 0;
		return HolderAt(storeCell, map) is { } holder && holder.CapacityAt(thing, storeCell, map, out capacity);
	}

	public static bool StackableAt(Thing thing, IntVec3 storeCell, Map map)
		=> HolderAt(storeCell, map) is { } holder && holder.StackableAt(thing, storeCell, map);

	// A storage comp on the cell's slot group parent wins, then any thing on the cell.
	// ReSharper disable SuspiciousTypeConversion.Global
	private static IHoldMultipleThings.IHoldMultipleThings HolderAt(IntVec3 storeCell, Map map)
		=> (map.haulDestinationManager.SlotGroupParentAt(storeCell) as ThingWithComps)?.AllComps.OfType<IHoldMultipleThings.IHoldMultipleThings>().FirstOrDefault()
		?? storeCell.GetThingList(map).OfType<IHoldMultipleThings.IHoldMultipleThings>().FirstOrDefault();
}
