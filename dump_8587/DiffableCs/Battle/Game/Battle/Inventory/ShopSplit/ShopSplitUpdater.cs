namespace Game.Battle.Inventory.ShopSplit;

public class ShopSplitUpdater : IUpdater
{
	private readonly DirtyCashModel _laptopDirtyCashModel; //Field offset: 0x10
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x18
	private readonly ShopSplitModel _splitModel; //Field offset: 0x20
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x28
	private readonly TraderSplitSliderDialogRules _traderSplitSliderDialogRules; //Field offset: 0x30
	private readonly long _playerPublicId; //Field offset: 0x38
	private Intentions _intention; //Field offset: 0x40

	public ShopSplitUpdater(ModalDialogModel modalDialogModel, ShopSplitModel shopSplitModel, PlayerEntityModel playerEntityModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, SettlementBonusModel settlementBonusModel, InputActions inputActions, DirtyCashModel laptopDirtyCashModel) { }

	private int GetMaxCount() { }

	public override void Update() { }

}

