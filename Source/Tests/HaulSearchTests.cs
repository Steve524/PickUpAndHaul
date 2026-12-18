using System.Linq;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using static PickUpAndHaul.WorkGiver_HaulToInventory;

namespace PickUpAndHaul.Tests;

public class HaulSearchTests
{
	// Small grid so ties and repeats happen often.
	static Thing At((int x, int z) p) => new() { Position = new IntVec3(p.x % 6, 0, p.z % 6) };
	static int Dist(Thing t, IntVec3 c) => (t.Position - c).LengthHorizontalSquared;

	// Rule (a3d1606, 9ae14a1): the next item picked is the nearest one to the last picked item;
	// ties go to the earliest in the list so every Multiplayer client picks the same thing.
	[Property]
	public Property FindClosestThingReturnsFirstNearest(NonEmptyArray<(byte, byte)> cells, (byte, byte) center)
	{
		var things = cells.Get.Select(c => At((c.Item1, c.Item2))).ToList();
		var root = new IntVec3(center.Item1 % 6, 0, center.Item2 % 6);
		var found = FindClosestThing(things, root, out var index);
		var min = things.Min(t => Dist(t, root));
		return (found == things[index] && index == things.FindIndex(t => Dist(t, root) == min)).ToProperty();
	}

	[Property]
	public bool FindClosestThingOnEmptyListIsNull((byte, byte) center)
		=> FindClosestThing([], new IntVec3(center.Item1, 0, center.Item2), out var i) is null && i == -1;

	// Rule (AlexTD's sorted scan): PotentialWorkThingsGlobal hands vanilla's closest-thing search a list
	// sorted nearest-first, so the search stops early instead of validating far items.
	[Property]
	public bool PositionComparerSortsNearestFirst((byte, byte)[] cells, (byte, byte) center)
	{
		var things = cells.Select(c => At((c.Item1, c.Item2))).ToList();
		var root = new IntVec3(center.Item1, 0, center.Item2);
		things.Sort(new ThingPositionComparer { rootCell = root });
		return things.Zip(things.Skip(1)).All(p => Dist(p.First, root) <= Dist(p.Second, root));
	}

	// Rule (d48fdff): store targets that compare equal hash equal, so the allocation dictionary
	// never holds one storage spot twice; a cell target and a container target are never equal.
	[Property]
	public bool StoreTargetEqualityMatchesHash((byte, byte) a, (byte, byte) b, bool aThing, bool bThing)
	{
		var shared = new Thing { thingIDNumber = 7 };
		StoreTarget Make((byte, byte) p, bool thing) => thing ? new(p.Item1 % 2 == 0 ? shared : new Thing { thingIDNumber = p.Item1 + 100 }) : new(new IntVec3(p.Item1 % 2, 0, p.Item2 % 2));
		var x = Make(a, aThing);
		var y = Make(b, bThing);
		var equal = x == y;
		return (!equal || x.GetHashCode() == y.GetHashCode())
			&& equal == y.Equals(x) && equal != (x != y) && x.Equals(x)
			&& (aThing == bThing || !equal);
	}

	[Property]
	public bool StoreTargetConvertsToTheRightTarget((byte, byte) p, bool asThing)
	{
		var thing = new Thing { thingIDNumber = 1 };
		var cell = new IntVec3(p.Item1, 0, p.Item2);
		LocalTargetInfo info = asThing ? new StoreTarget(thing) : new StoreTarget(cell);
		return asThing ? info.Thing == thing : info.Cell == cell && !info.HasThing;
	}
}
