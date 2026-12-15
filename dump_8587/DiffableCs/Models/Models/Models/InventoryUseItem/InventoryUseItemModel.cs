namespace Models.Models.InventoryUseItem;

public class InventoryUseItemModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10
	private readonly IPrimitiveData<ItemActionTypeDescription> _itemActionType; //Field offset: 0x18
	private readonly IPrimitiveData<InventorySlotDescription> _sourceInventorySlot; //Field offset: 0x20
	private readonly IPrimitiveData<PocketSlotDescription> _sourcePocketSlot; //Field offset: 0x28
	private readonly IPrimitiveData<InventorySlotDescription> _targetInventorySlot; //Field offset: 0x30
	private readonly IPrimitiveData<EquipSlotDescription> _targetEquipSlot; //Field offset: 0x38

	public long EndTs
	{
		 get { } //Length: 70
	}

	public bool IsStarted
	{
		 get { } //Length: 127
	}

	public ItemActionTypeDescription ItemActionType
	{
		 get { } //Length: 70
	}

	public InventorySlotDescription SourceInventorySlot
	{
		 get { } //Length: 70
	}

	public PocketSlotDescription SourcePocketSlot
	{
		 get { } //Length: 181
	}

	public EquipSlotDescription TargetEquipSlot
	{
		 get { } //Length: 181
	}

	public InventorySlotDescription TargetInventorySlot
	{
		 get { } //Length: 70
	}

	public InventoryUseItemModel(IPrimitiveData<Int64> endTs, IPrimitiveData<ItemActionTypeDescription> itemActionType, IPrimitiveData<InventorySlotDescription> sourceInventorySlot, IPrimitiveData<PocketSlotDescription> sourcePocketSlot, IPrimitiveData<InventorySlotDescription> targetInventorySlot, IPrimitiveData<EquipSlotDescription> targetEquipSlot) { }

	public long get_EndTs() { }

	public bool get_IsStarted() { }

	public ItemActionTypeDescription get_ItemActionType() { }

	public InventorySlotDescription get_SourceInventorySlot() { }

	public PocketSlotDescription get_SourcePocketSlot() { }

	public EquipSlotDescription get_TargetEquipSlot() { }

	public InventorySlotDescription get_TargetInventorySlot() { }

	public void Start(ItemActionTypeDescription itemActionType, InventorySlotDescription sourceInventorySlot, PocketSlotDescription sourcePocketSlot, InventorySlotDescription targetInventorySlot, EquipSlotDescription targetEquipSlot, long endUseTs) { }

	public void Stop() { }

}

