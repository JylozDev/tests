namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"itemActionProcess", "selectedQuickSlot", "pockets", "validationModel", "cooldownModel", "throwGrenadeRequest", "transformModel", "lookDirectionModel", null, null, null, null})]
public class FinishThrowItemSystem : System<ValueTuple`8<ItemActionProcessModel, SelectedQuickSlotModel, IPocketsModel, CharacterValidationModel, ThrowableItemCooldownModel, RequestModel`1<ValueTuple`3<GrenadeDescription, Vector3, Vector3>>, ITransformModel, ValueTuple`1<LookDirectionModel>>>
{

	public FinishThrowItemSystem() { }

	protected virtual void Tick(ITick tick) { }

	private bool TryGetItem(SelectedQuickSlotModel selectedQuickSlotModel, IPocketsModel pocketsModel, out InventoryItemDescription inventoryItemDescription) { }

}

