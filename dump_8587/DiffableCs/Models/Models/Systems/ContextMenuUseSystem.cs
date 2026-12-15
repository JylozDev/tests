namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"selectedQuickSlot", "quickSlotSelectProgress", "contextMenuUseItemModel", "itemActionProcess", "itemActionRequest", "selectQuickSlotRequest", "sprintModel"})]
public class ContextMenuUseSystem : System<ValueTuple`7<SelectedQuickSlotModel, QuickSlotSelectProgressModel, ContextMenuUseItemModel, ItemActionProcessModel, RequestModel`1<ItemActionTypeDescription>, RequestModel`1<QuickSlotDescription>, SprintModel>>
{

	public ContextMenuUseSystem() { }

	private void StopSprint(SprintModel sprintModel) { }

	protected virtual void Tick(ITick tick) { }

}

