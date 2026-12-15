namespace Game.Battle.Inventory;

public class ChipsItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ChipsInventoryModel <ChipsInventory>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventorySlotModel <Slot>k__BackingField; //Field offset: 0x20

	public override int Ammo
	{
		 get { } //Length: 107
	}

	public ChipsInventoryModel ChipsInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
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
		 get { } //Length: 5
	}

	public override IInventoryItemModel ItemModel
	{
		 get { } //Length: 73
	}

	public override IRevealContainerModel RevealContainerModel
	{
		 get { } //Length: 137
	}

	public override bool Revealed
	{
		 get { } //Length: 3
	}

	public override IInventorySlotModel Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChipsItemMoveContext(int entityId, ChipsInventoryModel inventory, InventorySlotDescription slotDescription) { }

	public override int get_Ammo() { }

	[CompilerGenerated]
	public ChipsInventoryModel get_ChipsInventory() { }

	public override int get_Count() { }

	public override int get_CumulativePoints() { }

	public override int get_Durability() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public override IInventoryModel get_Inventory() { }

	public override IInventoryItemModel get_ItemModel() { }

	public override IRevealContainerModel get_RevealContainerModel() { }

	public override bool get_Revealed() { }

	[CompilerGenerated]
	public override IInventorySlotModel get_Slot() { }

}

