namespace Game.Battle.Builder;

public class StorageBuilderSlotModel : BuilderSlotModel
{
	private readonly IPrimitiveModel<StorageDescription> _model; //Field offset: 0x28
	private readonly StorageBoxModel _storageBoxModel; //Field offset: 0x30
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x38
	private readonly ExpiringResourceModel _changeFurnitureExpiringResource; //Field offset: 0x40

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 186
	}

	public StorageBuilderSlotModel(int entityId, IPrimitiveModel<StorageDescription> model, StorageBoxModel storageBoxModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

