namespace Models.References.MoneyWorkbench;

public static class MoneyWorkbenchLaunderingDescription
{
	public const int MaxCashAmount = 2147483647; //Field offset: 0x0
	public const int TakeCashStep = 25000; //Field offset: 0x0
	private static readonly InventoryItemDescription _cashItem; //Field offset: 0x0

	public static int DirtyCashPerPeriodBase
	{
		 get { } //Length: 167
	}

	public static float DirtyToCleanCashModifier
	{
		 get { } //Length: 169
	}

	public static long Period
	{
		 get { } //Length: 168
	}

	private static MoneyWorkbenchLaunderingDescription() { }

	public static int get_DirtyCashPerPeriodBase() { }

	public static float get_DirtyToCleanCashModifier() { }

	public static long get_Period() { }

	public static int GetCashPileIndexByAmount(int amount, Int32[] moneyWorkbenchCashPileSizeIntervals) { }

	public static bool TryGetRecyclableItemDirtyCashValue(InventoryItemDescription item, out int value) { }

}

