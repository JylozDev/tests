namespace Game.Battle.Inventory.Tooltip;

public class TooltipCollectButtonUpdater : UpdaterPoolItem, IUpdater
{
	private TooltipModel _tooltipModel; //Field offset: 0x20
	private ItemTooltipView _itemTooltipView; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x38
	private InventoryModels _inventoryModels; //Field offset: 0x40
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private ITooltipContext _tooltipContext; //Field offset: 0x50

	public TooltipCollectButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TooltipCollectButtonUpdater Init(TooltipModel tooltipModel, ItemTooltipView itemTooltipView, InventoryIntention inventoryIntention, CurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel) { }

	private bool IsActive(ITooltipContext tooltipContext) { }

	private bool IsInteractable(ITooltipContext tooltipContext) { }

	protected virtual void OnUpdate() { }

}

