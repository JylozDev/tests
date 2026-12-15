namespace Models.Utils.Extensions;

[Extension]
public static class InventorySlotExtension
{

	[Extension]
	public static void Dec(IInventorySlotModel model, int amount = 1) { }

}

