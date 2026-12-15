namespace Game.Battle.Builder;

public class CollectionTableBuilderSlotModel : BuilderSlotModel
{
	private readonly IPrimitiveModel<CollectionTableDescription> _model; //Field offset: 0x28
	private readonly ICollectionTableModel _collectionTableModel; //Field offset: 0x30
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x38
	private readonly ExpiringResourceModel _changeFurnitureExpiringResource; //Field offset: 0x40

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 186
	}

	public CollectionTableBuilderSlotModel(int entityId, IPrimitiveModel<CollectionTableDescription> model, ICollectionTableModel collectionTableModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

