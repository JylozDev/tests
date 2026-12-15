namespace Game.Realm.BuySettlement;

public class BuySettlementInfoUpdater : IUpdater
{
	private readonly BuySettlementDialogModel _buySettlementDialogModel; //Field offset: 0x10
	private readonly BuySettlementView _view; //Field offset: 0x18
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x20
	private readonly SettlementOwnersModel _settlementOwnersModel; //Field offset: 0x28
	private readonly TierDescription _tier; //Field offset: 0x30
	private readonly SectorDescription _sector; //Field offset: 0x38
	private readonly SettlementDescription _settlement; //Field offset: 0x40
	private readonly RealmVersion _realmVersion; //Field offset: 0x48
	private bool _isInitialized; //Field offset: 0x4C
	private readonly PointerButtonsItemModel _itemsForTooltipModel; //Field offset: 0x50

	public BuySettlementInfoUpdater(BuySettlementDialogModel buySettlementDialogModel, GlobalModel globalModel, BuySettlementView view, GlobalScreenContent globalScreenContent, InventoryItemViewDescriptions inventoryItemViewDescriptions, PointerButtonsItemModel itemsForTooltipModel) { }

	public override void Update() { }

}

