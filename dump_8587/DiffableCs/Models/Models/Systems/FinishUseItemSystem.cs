namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "health", "itemActionProcess", "selectedQuickSlot", "pockets", "armorModel", "inventoryModel", "contextMenuUseItemModel", "transformModel", "validationModel", "timeEffectsModel", "cooldownModel", "characterControllerModel", "itemActionRequest", "role", null, null, null, null, null, null, null, null, null})]
public class FinishUseItemSystem : System<ValueTuple`8<Int32, HealthModel, ItemActionProcessModel, SelectedQuickSlotModel, IPocketsModel, ArmorModel, IInventoryModel, ValueTuple`8<ContextMenuUseItemModel, ITransformModel, CharacterValidationModel, ITimeEffectsModel, UsableItemCooldownModel, CharacterControllerModel, RequestModel`1<ItemActionTypeDescription>, ValueTuple`1<IPrimitiveModel`1<PlayerRoleDescription>>>>>
{
	private readonly IBattleSystemsAnalyticsModel _analyticsModel; //Field offset: 0x38

	public FinishUseItemSystem(IBattleSystemsAnalyticsModel analyticsModel) { }

	private bool CheckStopUseOnFall(UsableItemDescription usableItem, CharacterControllerModel characterControllerModel) { }

	protected virtual void Tick(ITick tick) { }

}

