namespace Game.Battle.Inventory;

public class EquipItemMoveContext : IItemMoveContext
{
	[CompilerGenerated]
	private readonly IEquipAmmoModel <AmmoModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IEquipSlotModel <Slot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InventorySlotDescription <EmptyInventorySlotDescription>k__BackingField; //Field offset: 0x20

	public override int Ammo
	{
		 get { } //Length: 215
	}

	public IEquipAmmoModel AmmoModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int Count
	{
		 get { } //Length: 6
	}

	public override int CumulativePoints
	{
		 get { } //Length: 3
	}

	public override int Durability
	{
		 get { } //Length: 107
	}

	public InventorySlotDescription EmptyInventorySlotDescription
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

	public IEquipSlotModel Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EquipItemMoveContext(IEquipAmmoModel ammoModel, IEquipSlotModel slot) { }

	public EquipItemMoveContext(IEquipAmmoModel ammoModel, IEquipSlotModel slot, InventorySlotDescription emptyInventorySlotDescription) { }

	public override int get_Ammo() { }

	[CompilerGenerated]
	public IEquipAmmoModel get_AmmoModel() { }

	public override int get_Count() { }

	public override int get_CumulativePoints() { }

	public override int get_Durability() { }

	[CompilerGenerated]
	public InventorySlotDescription get_EmptyInventorySlotDescription() { }

	public override IInventoryItemModel get_ItemModel() { }

	public override IRevealContainerModel get_RevealContainerModel() { }

	public override bool get_Revealed() { }

	[CompilerGenerated]
	public IEquipSlotModel get_Slot() { }

}

