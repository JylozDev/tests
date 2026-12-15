namespace Game.Battle.VendorTree;

public class VendorTreeRequirementsViewUpdater : IUpdater
{
	private readonly VendorTreeDialogModel _model; //Field offset: 0x10
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x18
	private readonly BattleModeDescription _battleMode; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x30
	private readonly CoinsModel _coinsModel; //Field offset: 0x38
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x40
	private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes; //Field offset: 0x48
	private readonly PointerButtonsItemModel _itemsForTooltipModel; //Field offset: 0x50
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x58
	private readonly NumberSuffixViewDescriptions _numberSuffixViewDescriptions; //Field offset: 0x60
	private readonly Text _unlockLocalize; //Field offset: 0x68
	private readonly Text<Money, String> _unlockWithPriceLocalize; //Field offset: 0x70
	private readonly VendorTreeRequirementsView _view; //Field offset: 0x78
	private readonly CompositeButtonView _buttonView; //Field offset: 0x80
	private readonly LocalizeStringEvent _buttonLocalize; //Field offset: 0x88
	private readonly string _enoughMoneyColor; //Field offset: 0x90
	private readonly string _notEnoughMoneyColor; //Field offset: 0x98
	private readonly string _enoughMoneyColorOnInactive; //Field offset: 0xA0
	private VendorTreeNodeDescription _selectedNode; //Field offset: 0xA8
	private VendorTreeNodeParams _selectedNodeParams; //Field offset: 0xB0
	private bool _isUnlocked; //Field offset: 0xB8
	private bool _isLockedByImprisonmentYears; //Field offset: 0xB9
	private bool _isLoadingItems; //Field offset: 0xBA

	public VendorTreeRequirementsViewUpdater(VendorTreeDialogModel model, RegionUserSettlementModel settlementModel, BattleModeDescription battleMode, BattleModel battleModel, PointerButtonsItemModel itemsForTooltipModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, VendorTreeTooltipView infoPanelView) { }

	private void RedrawBankAccountCondition() { }

	private void RedrawItemsCondition() { }

	private void RedrawRequirementNodesCondition() { }

	private void RedrawTierCondition() { }

	private void RedrawUnlockButtonView() { }

	public override void Update() { }

	private void UpdateItemsCount() { }

}

