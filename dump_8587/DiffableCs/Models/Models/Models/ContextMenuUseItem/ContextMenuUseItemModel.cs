namespace Models.Models.ContextMenuUseItem;

public class ContextMenuUseItemModel
{
	private const int _logsLimit = 10; //Field offset: 0x0
	private readonly IPrimitiveData<ItemActionTypeDescription> _contextMenuUseItemActionType; //Field offset: 0x10
	private readonly IPrimitiveData<QuickSlotDescription> _rememberedQuickSlot; //Field offset: 0x18
	private readonly IPrimitiveData<InventorySlotDescription> _targetInventorySlot; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsUsed>k__BackingField; //Field offset: 0x28
	private readonly Queue<String> _logs; //Field offset: 0x30

	public InventorySlotDescription InventorySlotTarget
	{
		 get { } //Length: 181
	}

	public bool IsActive
	{
		 get { } //Length: 77
	}

	public bool IsUsed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ItemActionTypeDescription ItemActionType
	{
		 get { } //Length: 70
	}

	public QuickSlotDescription RememberedQuickSlot
	{
		 get { } //Length: 181
	}

	public ContextMenuUseItemModel(IPrimitiveData<ItemActionTypeDescription> contextMenuUseItemActionType, IPrimitiveData<QuickSlotDescription> rememberedQuickSlot, IPrimitiveData<InventorySlotDescription> targetInventorySlot) { }

	private void AddLog(string message) { }

	public InventorySlotDescription get_InventorySlotTarget() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	public bool get_IsUsed() { }

	public ItemActionTypeDescription get_ItemActionType() { }

	public QuickSlotDescription get_RememberedQuickSlot() { }

	public string GetLogs() { }

	public void Set(ItemActionTypeDescription itemActionType, QuickSlotDescription rememberedQuickSlot, InventorySlotDescription inventorySlotTarget) { }

	[CompilerGenerated]
	public void set_IsUsed(bool value) { }

	public void Unset() { }

}

