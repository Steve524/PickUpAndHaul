namespace PickUpAndHaul;

internal class CompatHelper
{
	public static bool CeOverweight(Pawn pawn)
	{
		return false; // CE's own CompInventory decides; this hook is kept for the work giver.
	}
}