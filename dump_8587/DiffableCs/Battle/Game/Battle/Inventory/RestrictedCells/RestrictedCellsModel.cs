namespace Game.Battle.Inventory.RestrictedCells;

public class RestrictedCellsModel
{
	private readonly Dictionary<IInventorySlotModel, Boolean> _inventoryRestrictedSlots; //Field offset: 0x10
	private readonly Dictionary<IEquipSlotModel, Boolean> _equipRestrictedSlots; //Field offset: 0x18
	private readonly Dictionary<IPocketSlotModel, Boolean> _pocketRestrictedSlots; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<IInventorySlotModel, Boolean> <InventoryRestrictedSlots>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<IEquipSlotModel, Boolean> <EquipRestrictedSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<IPocketSlotModel, Boolean> <PocketRestrictedSlots>k__BackingField; //Field offset: 0x38

	public ReadOnlyDictionaryNonAlloc<IEquipSlotModel, Boolean> EquipRestrictedSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, Boolean> InventoryRestrictedSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyDictionaryNonAlloc<IPocketSlotModel, Boolean> PocketRestrictedSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RestrictedCellsModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<IEquipSlotModel, Boolean> get_EquipRestrictedSlots() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, Boolean> get_InventoryRestrictedSlots() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<IPocketSlotModel, Boolean> get_PocketRestrictedSlots() { }

	public void SetEquipSlot(IEquipSlotModel inventorySlotModel, bool isActive) { }

	public void SetInventorySlot(IInventorySlotModel inventorySlotModel, bool isActive) { }

	public void SetPocketSlot(IPocketSlotModel inventorySlotModel, bool isActive) { }

	private void SetSlot(Dictionary<T, Boolean> dictionary, T inventorySlotModel, bool isActive) { }

}

