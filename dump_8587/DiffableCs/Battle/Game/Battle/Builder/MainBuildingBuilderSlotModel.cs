namespace Game.Battle.Builder;

public class MainBuildingBuilderSlotModel : BuilderSlotModel, IBuildingBuilderSlotModel
{
	private readonly PlotModel _plotModel; //Field offset: 0x28

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 100
	}

	public MainBuildingBuilderSlotModel(int entityId, PlotModel plotModel, BuilderSlotViewDescription slotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public override bool HasLootEntity() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

