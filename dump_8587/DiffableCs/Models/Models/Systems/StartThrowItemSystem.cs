namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"itemActionRequest", "validationModel", "selectedQuickSlot", "quickSlots", "itemActionProcess"})]
public class StartThrowItemSystem : System<ValueTuple`5<RequestModel`1<ItemActionTypeDescription>, CharacterValidationModel, SelectedQuickSlotModel, QuickSlotsModel, ItemActionProcessModel>>
{

	public StartThrowItemSystem() { }

	protected virtual void Tick(ITick tick) { }

}

