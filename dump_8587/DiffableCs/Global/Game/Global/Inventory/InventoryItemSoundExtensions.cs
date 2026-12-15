namespace Game.Global.Inventory;

[Extension]
public static class InventoryItemSoundExtensions
{

	[Extension]
	public static Event GetDragEvent(InventoryItemDescription itemDescription, InventoryItemViewDescriptions viewDescriptions, InventoryItemTypeViewDescriptions typeViewDescriptions) { }

	[Extension]
	public static Event GetDropEvent(InventoryItemDescription itemDescription, InventoryItemViewDescriptions viewDescriptions, InventoryItemTypeViewDescriptions typeViewDescriptions) { }

	private static Event GetEvent(Event itemEvent, Event typeEvent) { }

}

