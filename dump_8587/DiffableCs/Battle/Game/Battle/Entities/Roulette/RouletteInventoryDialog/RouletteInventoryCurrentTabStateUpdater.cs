namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog;

public class RouletteInventoryCurrentTabStateUpdater : UpdaterPoolItem, IUpdater
{
	private RouletteBarterModel _barterModel; //Field offset: 0x20
	private TabData<RouletteTab> _currentTab; //Field offset: 0x28
	private CharacterRouletteRewardModel _characterRouletteReward; //Field offset: 0x30
	private RouletteInventoryDialogView _dialogView; //Field offset: 0x38
	private List<IUpdater> _mainInputUpdaters; //Field offset: 0x40
	private RouletteInventoryDialogInputUpdater _inventoryInputUpdater; //Field offset: 0x48
	private RouletteBarterInputUpdater _barterInputUpdater; //Field offset: 0x50
	private RouletteTab _state; //Field offset: 0x58
	private bool _wasReward; //Field offset: 0x5C

	public RouletteInventoryCurrentTabStateUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteInventoryCurrentTabStateUpdater Init(RouletteBarterModel barterModel, TabData<RouletteTab> currentTab, CharacterRouletteRewardModel characterRouletteReward, RouletteInventoryDialogView dialogView, List<IUpdater> mainInputUpdaters, RouletteInventoryDialogInputUpdater inventoryInputUpdater, RouletteBarterInputUpdater barterInputUpdater) { }

	protected virtual void OnUpdate() { }

	private void UpdateState() { }

}

