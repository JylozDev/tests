namespace Game.Battle.Inventory;

public class TouchHoverableSlotsUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TooltipMiniModel _tooltipModel; //Field offset: 0x18
	private readonly InventoryModels _inventoryModels; //Field offset: 0x20

	public TouchHoverableSlotsUpdater(InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel, TooltipMiniModel tooltipModel) { }

	public override void Update() { }

}

