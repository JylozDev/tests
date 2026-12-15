namespace Game.Battle.Buyer;

public class BuyerTooltipUpdater : UpdaterPoolItem, IUpdater
{
	private GlobalModel _globalModel; //Field offset: 0x20
	private BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private BuyerDialogModel _buyerDialogModel; //Field offset: 0x30
	private PlayerEntityModel _playerEntityModel; //Field offset: 0x38
	private IInventoryModel _inventoryModel; //Field offset: 0x40
	private readonly List<IUpdater> _updaters; //Field offset: 0x48
	private TooltipMiniContext _tooltipContext; //Field offset: 0x50
	private bool _needUpdateContext; //Field offset: 0x58

	public BuyerTooltipUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private List<ValueTuple`3<String, String, Boolean>> GetBuyerBonusesInfo() { }

	public BuyerTooltipUpdater Init(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, BuyerDialogUpdaterView buyerDialogUpdaterView, BuyerDialogModel buyerDialogModel, PlayerEntityModel playerEntityModel, IInventoryModel inventoryModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private void UpdateTooltipContext() { }

}

