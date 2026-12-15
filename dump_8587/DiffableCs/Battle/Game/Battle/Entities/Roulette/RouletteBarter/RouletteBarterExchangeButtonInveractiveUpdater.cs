namespace Game.Battle.Entities.Roulette.RouletteBarter;

public class RouletteBarterExchangeButtonInveractiveUpdater : UpdaterPoolItem, IUpdater
{
	private RouletteBarterModel _barterModel; //Field offset: 0x20
	private TabData<RouletteTab> _currentTab; //Field offset: 0x28
	private IInventoryModel _playerInventory; //Field offset: 0x30
	private ChangedSlotsInventoryModel _changedSlotsInventoryModel; //Field offset: 0x38
	private CompositeButtonView _buttonView; //Field offset: 0x40
	private RouletteTab _wasTab; //Field offset: 0x48
	private int _recipeIndex; //Field offset: 0x4C

	public RouletteBarterExchangeButtonInveractiveUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteBarterExchangeButtonInveractiveUpdater Init(RouletteBarterModel barterModel, TabData<RouletteTab> currentTab, IInventoryModel playerInventory, ChangedSlotsInventoryModel changedSlotsInventoryModel, CompositeButtonView buttonView) { }

	private bool IsExchangeActive() { }

	protected virtual void OnUpdate() { }

}

