namespace Game.Battle.UiUpdater;

public class BattleTooltipIntentionUpdater : TooltipIntentionUpdater
{
	private InventorySelectedModel _inventorySelectedModel; //Field offset: 0x28
	private ShopSplitModel _shopSplitModel; //Field offset: 0x30
	private ItemSplitModel _itemSplitModel; //Field offset: 0x38

	public BattleTooltipIntentionUpdater() { }

	protected virtual void Dispose() { }

	public BattleTooltipIntentionUpdater Init(TooltipModel tooltipModel, InventoryModels inventoryModels) { }

	protected virtual void OnUpdate() { }

}

