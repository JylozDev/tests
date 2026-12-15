namespace Game.Battle.Builder;

public class BuilderDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private GlobalUISoundModel _globalUISoundModel; //Field offset: 0x30
	private BattleUISoundModel _battleUISoundModel; //Field offset: 0x38
	private GlobalModel _globalModel; //Field offset: 0x40
	private IDisposable _disposableContent; //Field offset: 0x48
	private IDisposable _defenseDurabilityContent; //Field offset: 0x50

	public BuilderDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private BuilderSlotsModel CreateBuilderSlotsModel(int privateModelEntityId, BattleModel battleModel) { }

	protected virtual void Dispose() { }

	private int GetFirstSlotEntityId(BuilderSlotsModel builderSlotsModel) { }

	public BuilderDialogUpdater Init(Builder currentInventoryModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, List<IUpdater> mainInputUpdaters, BattleModel battleModel, GlobalModel globalModel, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private void PlayOpen(int entityId, BattleModel battleModel) { }

	private bool TryGetResetByRaidLock(int privateModelEntityId, BattleModel battleModel, out DefenseBlockPublicModel defenseBlockPublicModel) { }

}

