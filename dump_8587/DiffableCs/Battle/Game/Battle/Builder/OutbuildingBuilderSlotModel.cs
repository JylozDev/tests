namespace Game.Battle.Builder;

public class OutbuildingBuilderSlotModel : BuilderSlotModel, IBuildingBuilderSlotModel
{
	private readonly OutbuildingSlotDescription _slotDescription; //Field offset: 0x28
	private readonly IPrimitiveModel<OutbuildingDescription> _model; //Field offset: 0x30
	private readonly PlotModel _plotModel; //Field offset: 0x38

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 91
	}

	public OutbuildingBuilderSlotModel(int entityId, OutbuildingSlotDescription slotDescription, IPrimitiveModel<OutbuildingDescription> model, PlotModel plotModel, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public override bool HasLootEntity() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

