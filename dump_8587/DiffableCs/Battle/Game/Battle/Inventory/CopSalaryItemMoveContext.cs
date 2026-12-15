namespace Game.Battle.Inventory;

public class CopSalaryItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventorySlotModel <Slot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IRevealContainerModel <RevealContainerModel>k__BackingField; //Field offset: 0x28

	public override int Ammo
	{
		 get { } //Length: 107
	}

	public override int Count
	{
		 get { } //Length: 107
	}

	public override int CumulativePoints
	{
		 get { } //Length: 107
	}

	public override int Durability
	{
		 get { } //Length: 107
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public override IInventoryModel Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IInventoryItemModel ItemModel
	{
		 get { } //Length: 73
	}

	public override IRevealContainerModel RevealContainerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool Revealed
	{
		 get { } //Length: 16
	}

	public override IInventorySlotModel Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopSalaryItemMoveContext(int entityId, IRevealContainerModel revealContainerModel, IInventoryModel inventory, IInventorySlotModel slot) { }

	public override int get_Ammo() { }

	public override int get_Count() { }

	public override int get_CumulativePoints() { }

	public override int get_Durability() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public override IInventoryModel get_Inventory() { }

	public override IInventoryItemModel get_ItemModel() { }

	[CompilerGenerated]
	public override IRevealContainerModel get_RevealContainerModel() { }

	public override bool get_Revealed() { }

	[CompilerGenerated]
	public override IInventorySlotModel get_Slot() { }

}

