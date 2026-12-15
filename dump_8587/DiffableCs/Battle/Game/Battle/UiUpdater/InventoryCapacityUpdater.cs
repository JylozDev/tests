namespace Game.Battle.UiUpdater;

public class InventoryCapacityUpdater : IUpdater
{
	private readonly InventoryCapacityView _view; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"count", "max"})]
	private Nullable<ValueTuple`2<Int32, Int32>> _wasCapacity; //Field offset: 0x20

	public InventoryCapacityUpdater(InventoryCapacityView view, IBattleEntitiesModel battleEntitiesModel) { }

	private ValueTuple<Int32, Int32> GetCapacity(IInventoryModel inventoryModel, BusySlotsModel busySlotsModel) { }

	public override void Update() { }

}

