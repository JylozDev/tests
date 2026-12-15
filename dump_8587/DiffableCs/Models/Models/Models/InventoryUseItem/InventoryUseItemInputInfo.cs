namespace Models.Models.InventoryUseItem;

public class InventoryUseItemInputInfo
{
	[CompilerGenerated]
	private readonly ItemActionTypeDescription <ItemActionType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InventorySlotDescription <SourceInventorySlot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PocketSlotDescription <SourcePocketSlot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventorySlotDescription <TargetInventorySlot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly EquipSlotDescription <TargetEquipSlot>k__BackingField; //Field offset: 0x30

	public ItemActionTypeDescription ItemActionType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventorySlotDescription SourceInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PocketSlotDescription SourcePocketSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EquipSlotDescription TargetEquipSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventorySlotDescription TargetInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryUseItemInputInfo(ItemActionTypeDescription itemActionType, InventorySlotDescription sourceInventorySlot, PocketSlotDescription sourcePocketSlot, InventorySlotDescription targetInventorySlot, EquipSlotDescription targetEquipSlot) { }

	[CompilerGenerated]
	public ItemActionTypeDescription get_ItemActionType() { }

	[CompilerGenerated]
	public InventorySlotDescription get_SourceInventorySlot() { }

	[CompilerGenerated]
	public PocketSlotDescription get_SourcePocketSlot() { }

	[CompilerGenerated]
	public EquipSlotDescription get_TargetEquipSlot() { }

	[CompilerGenerated]
	public InventorySlotDescription get_TargetInventorySlot() { }

}

