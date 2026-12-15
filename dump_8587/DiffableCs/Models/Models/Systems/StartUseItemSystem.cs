namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"itemActionRequest", "validationModel", "selectedQuickSlot", "quickSlots", "itemActionProcess"})]
public class StartUseItemSystem : System<ValueTuple`5<RequestModel`1<ItemActionTypeDescription>, CharacterValidationModel, SelectedQuickSlotModel, QuickSlotsModel, ItemActionProcessModel>>
{

	public StartUseItemSystem() { }

	protected virtual void Tick(ITick tick) { }

}

