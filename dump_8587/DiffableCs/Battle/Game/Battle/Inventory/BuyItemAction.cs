namespace Game.Battle.Inventory;

[IsReadOnly]
public struct BuyItemAction : IItemAction
{
	[CompilerGenerated]
	private readonly TraderItemMoveContext <From>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IItemMoveContext <To>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <TotalPrice>k__BackingField; //Field offset: 0x14

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public TraderItemMoveContext From
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IItemMoveContext To
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int TotalPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BuyItemAction(TraderItemMoveContext from, IItemMoveContext to, int count, int totalPrice) { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public TraderItemMoveContext get_From() { }

	[CompilerGenerated]
	public IItemMoveContext get_To() { }

	[CompilerGenerated]
	public int get_TotalPrice() { }

}

