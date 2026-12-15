namespace Game.Battle.Inventory;

public class InventoryItemInputAction : IUseItemAction
{
	[CompilerGenerated]
	private readonly IItemMoveContext <From>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IItemMoveContext <To>k__BackingField; //Field offset: 0x18

	public IItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IItemMoveContext To
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemInputAction(IItemMoveContext from, IItemMoveContext to) { }

	[CompilerGenerated]
	public IItemMoveContext get_From() { }

	[CompilerGenerated]
	public IItemMoveContext get_To() { }

}

