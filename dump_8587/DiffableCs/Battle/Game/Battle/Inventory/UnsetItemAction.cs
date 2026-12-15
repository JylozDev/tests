namespace Game.Battle.Inventory;

[IsReadOnly]
public struct UnsetItemAction : IItemAction
{
	[CompilerGenerated]
	private readonly IItemMoveContext <From>k__BackingField; //Field offset: 0x0

	public IItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public UnsetItemAction(IItemMoveContext from) { }

	[CompilerGenerated]
	public IItemMoveContext get_From() { }

}

