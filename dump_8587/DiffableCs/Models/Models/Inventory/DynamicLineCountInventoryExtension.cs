namespace Models.Inventory;

[Extension]
public static class DynamicLineCountInventoryExtension
{

	[Extension]
	private static int GetNotEmptyLineCount(IInventoryModel inventory) { }

	[Extension]
	public static void ResetLineCount(IInventoryModel inventory) { }

	[Extension]
	public static void RestrictLineCount(IInventoryModel inventory) { }

	[Extension]
	private static void SetLineCount(IInventoryModel inventory, int lineCount) { }

}

