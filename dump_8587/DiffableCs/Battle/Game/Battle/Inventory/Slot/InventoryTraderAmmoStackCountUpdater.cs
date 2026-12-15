namespace Game.Battle.Inventory.Slot;

public class InventoryTraderAmmoStackCountUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private SettlementBonusModel _settlementBonusModel; //Field offset: 0x28
	private CoinsModel _coinsModel; //Field offset: 0x30
	private TraderItemMoveContext _traderItemMoveContext; //Field offset: 0x38
	private DummyInventoryStackModel _stackModel; //Field offset: 0x40
	private long _playerPublicId; //Field offset: 0x48

	public InventoryTraderAmmoStackCountUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryTraderAmmoStackCountUpdater Init(BattleModel battleModel, TraderItemMoveContext traderItemMoveContext, DummyInventoryStackModel stackModel, long playerPublicId) { }

	protected virtual void OnUpdate() { }

}

