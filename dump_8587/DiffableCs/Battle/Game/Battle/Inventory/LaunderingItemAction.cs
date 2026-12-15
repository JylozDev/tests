namespace Game.Battle.Inventory;

public class LaunderingItemAction : IItemAction
{
	[CompilerGenerated]
	private readonly IItemMoveContext <From>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <ToEntityId>k__BackingField; //Field offset: 0x18

	public IItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ToEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LaunderingItemAction(IItemMoveContext from, int toEntityId) { }

	[CompilerGenerated]
	public IItemMoveContext get_From() { }

	[CompilerGenerated]
	public int get_ToEntityId() { }

}

