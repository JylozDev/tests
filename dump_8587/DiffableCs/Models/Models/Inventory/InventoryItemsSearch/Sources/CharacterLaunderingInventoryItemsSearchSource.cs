namespace Models.Inventory.InventoryItemsSearch.Sources;

[IsReadOnly]
public struct CharacterLaunderingInventoryItemsSearchSource
{
	public readonly CharacterLaunderingModel CharacterLaundering; //Field offset: 0x0
	public readonly LaunderingState State; //Field offset: 0x8

	public CharacterLaunderingInventoryItemsSearchSource(CharacterLaunderingModel characterLaundering, LaunderingState state) { }

}

