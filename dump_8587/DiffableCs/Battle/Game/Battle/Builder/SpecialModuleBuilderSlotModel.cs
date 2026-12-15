namespace Game.Battle.Builder;

public class SpecialModuleBuilderSlotModel : BuilderSlotModel
{
	private readonly IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> _slotModel; //Field offset: 0x28
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x30

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 234
	}

	public SpecialModuleBuilderSlotModel(int entityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual IItemMoveContext CreateMoveContext() { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

