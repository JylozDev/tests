namespace Game.Battle.Inventory;

[IsReadOnly]
public struct UnloadAmmoItemAction : IItemAction
{
	[CompilerGenerated]
	private readonly IItemMoveContext <From>k__BackingField; //Field offset: 0x0

	public IItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public UnloadAmmoItemAction(IItemMoveContext from) { }

	[CompilerGenerated]
	public IItemMoveContext get_From() { }

}

