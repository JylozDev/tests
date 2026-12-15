namespace Game.Battle.PlotLoot.Dialog;

public class PlotLootDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposable _viewContent; //Field offset: 0x28
	private BattleModel _battleModel; //Field offset: 0x30
	private PlotLoot _currentInventoryModel; //Field offset: 0x38

	public PlotLootDialogUpdater() { }

	[CompilerGenerated]
	private bool <Init>b__4_0() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotLootDialogUpdater Init(PlotLoot currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, PlotLootDialogModel dialogModel, IDataModel inventoryDataModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, List<IUpdater> mainInputUpdaters, Transform dialogContainer, InputActions inputActions, ValueTuple<String, String> owner, long removeTs, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

