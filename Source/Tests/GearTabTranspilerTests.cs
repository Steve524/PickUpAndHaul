using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using HarmonyLib;
using Color = UnityEngine.Color;
using Xunit;

namespace PickUpAndHaul.Tests;

// Rule (8facd2a, gear tab tint): the transpiler swaps exactly the first Color.white getter
// for GetColorForHauled(SelPawnForGear, thing) and leaves every other instruction alone.
public class GearTabTranspilerTests
{
	static readonly Type GearTab = typeof(Modbase).Assembly.GetType("PickUpAndHaul.GearTabPatch");
	static readonly MethodInfo DrawThingRow = AccessTools.Method(typeof(ITab_Pawn_Gear), nameof(ITab_Pawn_Gear.DrawThingRow));
	static readonly MethodInfo White = AccessTools.PropertyGetter(typeof(Color), nameof(Color.white));
	static readonly MethodInfo SelPawn = AccessTools.PropertyGetter(typeof(ITab_Pawn_Gear), nameof(ITab_Pawn_Gear.SelPawnForGear));
	static readonly MethodInfo GetColor = AccessTools.Method(GearTab, "GetColorForHauled");

	static List<CodeInstruction> Transpile(IEnumerable<CodeInstruction> input)
		=> ((IEnumerable<CodeInstruction>)AccessTools.Method(GearTab, "Transpiler").Invoke(null, [input, DrawThingRow])).ToList();

	static string Show(CodeInstruction i) => $"{i.opcode} {(i.operand is MethodBase m ? m.DeclaringType?.Name + "." + m.Name : i.operand)}";

	static IEnumerable<string> Expected(List<CodeInstruction> input)
	{
		var first = input.FindIndex(i => i.Calls(White));
		for (var k = 0; k < input.Count; k++)
		{
			if (k != first) { yield return Show(input[k]); continue; }
			yield return Show(new CodeInstruction(OpCodes.Ldarg_0));
			yield return Show(new CodeInstruction(OpCodes.Callvirt, SelPawn));
			yield return Show(new CodeInstruction(OpCodes.Ldarg_3)); // DrawThingRow(ref float y, float width, Thing thing, ...): thing is arg 3
			yield return Show(new CodeInstruction(OpCodes.Call, GetColor));
		}
	}

	[Fact]
	public void PatchesTheRealDrawThingRow()
	{
		var original = PatchProcessor.GetOriginalInstructions(DrawThingRow);
		Assert.Contains(original, i => i.Calls(White));
		var output = Transpile(original.Select(i => i.Clone()));
		Assert.Equal(Expected(original), output.Select(Show));
		Assert.Single(output, i => i.Calls(GetColor));
	}

	static readonly CodeInstruction[] Filler =
	[
		new(OpCodes.Nop), new(OpCodes.Ldarg_1), new(OpCodes.Ldc_I4_1), new(OpCodes.Pop),
		new(OpCodes.Call, AccessTools.PropertyGetter(typeof(Color), nameof(Color.grey))),
	];

	[Property]
	public Property ReplacesOnlyTheFirstWhite(bool[] whiteAt, int seed)
	{
		var input = whiteAt.Select((w, k) => w ? new CodeInstruction(OpCodes.Call, White) : Filler[Math.Abs(seed + k) % Filler.Length].Clone()).ToList();
		var output = Transpile(input.Select(i => i.Clone()));
		return Expected(input).SequenceEqual(output.Select(Show)).Label(string.Join(" | ", output.Select(Show)));
	}
}
