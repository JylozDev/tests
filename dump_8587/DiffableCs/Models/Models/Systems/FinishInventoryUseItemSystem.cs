namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "state", "inventoryUseItem", "inventory", "equipSlots", "equipAmmo", "pockets", "health", "transformModel", "validationModel", "timeEffectsModel", "cooldownModel", "inventoryUseItemRequest", null, null, null, null, null, null})]
public class FinishInventoryUseItemSystem : System<ValueTuple`8<Int32, IBattleCharacterStateModel, InventoryUseItemModel, IInventoryModel, IEquipSlotsModel, IEquipAmmoModel, IPocketsModel, ValueTuple`6<HealthModel, ITransformModel, CharacterValidationModel, ITimeEffectsModel, UsableItemCooldownModel, RequestModel`1<InventoryUseItemInputInfo>>>>
{
	private readonly IBattleSystemsAnalyticsModel _analyticsModel; //Field offset: 0x38

	public FinishInventoryUseItemSystem(IBattleSystemsAnalyticsModel analyticsModel) { }

	private void RestoreArmor(UsableItemDescription usableItem, InventoryUseItemModel inventoryUseItem, IInventoryModel inventory, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo) { }

	protected virtual void Tick(ITick tick) { }

}

