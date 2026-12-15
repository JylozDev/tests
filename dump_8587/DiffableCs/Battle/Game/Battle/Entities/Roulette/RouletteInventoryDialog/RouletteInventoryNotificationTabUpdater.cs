namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog;

public class RouletteInventoryNotificationTabUpdater : UpdaterPoolItem, IUpdater
{
	private CharacterRouletteRewardModel _model; //Field offset: 0x20
	private TabData<RouletteTab> _currentTab; //Field offset: 0x28
	private NewContentIndicatorView _view; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public RouletteInventoryNotificationTabUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteInventoryNotificationTabUpdater Init(CharacterRouletteRewardModel model, TabData<RouletteTab> currentTab, NewContentIndicatorView view) { }

	protected virtual void OnUpdate() { }

}

