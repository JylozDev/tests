namespace Game.Battle.Builder;

public abstract class BuilderSlotModel : IItemSlotModel
{
	[CompilerGenerated]
	private readonly BuilderSlotViewDescription <SlotViewDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventoryItemModel <InventoryItemModel>k__BackingField; //Field offset: 0x20

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public abstract InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 0
	}

	public override IInventoryItemModel InventoryItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderSlotViewDescription SlotViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected BuilderSlotModel(int entityId, BuilderSlotViewDescription slotViewDescription) { }

	public abstract bool CheckCooldown(long now) { }

	public abstract bool CheckShowModalOnMove(long now) { }

	public abstract bool CheckType(InventoryItemDescription itemDescription) { }

	public override IItemMoveContext CreateMoveContext() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public abstract InventoryItemDescription get_InventoryItemDescription() { }

	[CompilerGenerated]
	public override IInventoryItemModel get_InventoryItemModel() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_SlotViewDescription() { }

	public abstract bool IsBlockedByBreachedObjects(long now) { }

	public abstract bool IsBlockedByLootObjects(long now) { }

	public abstract bool IsBlockedByRaidLock(long now) { }

}

