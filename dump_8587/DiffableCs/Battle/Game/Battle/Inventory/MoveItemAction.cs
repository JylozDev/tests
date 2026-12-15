namespace Game.Battle.Inventory;

[IsReadOnly]
public struct MoveItemAction : IItemAction
{
	[CompilerGenerated]
	private readonly IItemMoveContext <From>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IItemMoveContext <To>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x10

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public IItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IItemMoveContext To
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoveItemAction(IItemMoveContext from, IItemMoveContext to, int count) { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public IItemMoveContext get_From() { }

	[CompilerGenerated]
	public IItemMoveContext get_To() { }

}

