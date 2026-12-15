namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog;

public class RouletteTabsClickInputUpdater : UpdaterPoolItem, IUpdater
{
	private TabData<RouletteTab> _currentTab; //Field offset: 0x20
	private GlobalUISoundModel _soundModel; //Field offset: 0x28
	private List<ChosenTabView`1<RouletteTab>> _tabsViews; //Field offset: 0x30
	private RouletteTab _wasTab; //Field offset: 0x38

	public RouletteTabsClickInputUpdater() { }

	private void ClickTab(RouletteTab tab) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RouletteTabsClickInputUpdater Init(TabData<RouletteTab> currentTab, GlobalUISoundModel soundModel, List<ChosenTabView`1<RouletteTab>> tabsViews) { }

	protected virtual void OnUpdate() { }

	private void SetTabActive() { }

}

