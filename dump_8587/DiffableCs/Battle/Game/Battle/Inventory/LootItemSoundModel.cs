namespace Game.Battle.Inventory;

public class LootItemSoundModel
{
	private readonly List<InventoryItemDescription> _dropItems; //Field offset: 0x10
	[CompilerGenerated]
	private bool <ReceivedLootRarity>k__BackingField; //Field offset: 0x18

	public IReadOnlyList<InventoryItemDescription> DropItems
	{
		 get { } //Length: 5
	}

	public bool ReceivedLootRarity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LootItemSoundModel() { }

	public void AddAllLoot(IEnumerable<IItemMoveContext> itemMoveContexts) { }

	public void AddDrop(IItemMoveContext itemMoveContext) { }

	public void ClearDrop() { }

	public IReadOnlyList<InventoryItemDescription> get_DropItems() { }

	[CompilerGenerated]
	public bool get_ReceivedLootRarity() { }

	[CompilerGenerated]
	public void set_ReceivedLootRarity(bool value) { }

}

