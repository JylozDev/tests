namespace Game.Battle.Inventory;

public class TraderItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	[CompilerGenerated]
	private readonly IInventorySlotModel <Slot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BuyItemSlotModel <BuyItemSlotModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TraderInventoryModel <TraderInventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x30

	public override int Ammo
	{
		 get { } //Length: 107
	}

	public BuyItemSlotModel BuyItemSlotModel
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
		 get { } //Length: 4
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

	public TraderInventoryModel TraderInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderItemMoveContext(TraderInventoryModel inventory, IInventorySlotModel slot) { }

	public override int get_Ammo() { }

	[CompilerGenerated]
	public BuyItemSlotModel get_BuyItemSlotModel() { }

	public override int get_Count() { }

	public override int get_CumulativePoints() { }

	public override int get_Durability() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public override IInventoryModel get_Inventory() { }

	public override IInventoryItemModel get_ItemModel() { }

	public override IRevealContainerModel get_RevealContainerModel() { }

	public override bool get_Revealed() { }

	[CompilerGenerated]
	public override IInventorySlotModel get_Slot() { }

	[CompilerGenerated]
	public TraderInventoryModel get_TraderInventory() { }

	public int GetBuyCount(bool alwaysFullStack) { }

}

