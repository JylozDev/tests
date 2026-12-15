namespace Game.Battle.InventoryContainer;

public class InventoryContainerDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly List<IUpdater> _mainInputUpdaters; //Field offset: 0x28
	private GlobalModel _globalModel; //Field offset: 0x30
	private BattleModel _battleModel; //Field offset: 0x38
	private InputHandlersManager _inputHandlersManager; //Field offset: 0x40
	private IInputHandler _inputHandler; //Field offset: 0x48

	public InventoryContainerDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryContainerDialogUpdater Init(GlobalModel globalModel, BattleModel battleModel, InteractRaycastModel interactRaycastModel, InputActions inputActions, UpdaterPool updaterPool, InputHandlersManager inputHandlersManager, Transform canvasParent, Camera uiCamera, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, GlobalScreenContent globalScreenContent, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

