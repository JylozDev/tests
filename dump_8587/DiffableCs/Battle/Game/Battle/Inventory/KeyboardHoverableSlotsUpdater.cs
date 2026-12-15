namespace Game.Battle.Inventory;

public class KeyboardHoverableSlotsUpdater : UpdaterPoolItem, IUpdater
{
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private TooltipMiniModel _tooltipModel; //Field offset: 0x28
	private InventoryModels _inventoryModels; //Field offset: 0x30
	private IItemMoveContext _hoveredContext; //Field offset: 0x38

	public KeyboardHoverableSlotsUpdater() { }

	private void ClearHoveredTooltip() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardHoverableSlotsUpdater Init(InventoryModels inventoryModels, BattleModel battleModel, TooltipMiniModel tooltipModel) { }

	protected virtual void OnUpdate() { }

}

