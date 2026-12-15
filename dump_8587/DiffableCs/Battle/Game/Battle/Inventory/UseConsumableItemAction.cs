namespace Game.Battle.Inventory;

[IsReadOnly]
public struct UseConsumableItemAction : IItemAction
{
	[CompilerGenerated]
	private readonly IItemMoveContext <From>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <InventoryEntityId>k__BackingField; //Field offset: 0x8

	public IItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int InventoryEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public UseConsumableItemAction(IItemMoveContext from, int inventoryEntityId) { }

	[CompilerGenerated]
	public IItemMoveContext get_From() { }

	[CompilerGenerated]
	public int get_InventoryEntityId() { }

}

