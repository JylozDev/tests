namespace Game.Battle.Entities.LocationLootables;

public class LocationRandomLootObjectViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20
	private string _id; //Field offset: 0x28
	private LootObjectItemDescription _item; //Field offset: 0x30
	private LootObjectViewDescription _viewDescription; //Field offset: 0x38
	private bool _isCreated; //Field offset: 0x40
	private RandomLootObjectModel _randomLootObjectModel; //Field offset: 0x48
	private LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x50
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x58
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x60
	private UseEntityCommandDescription _useEntityCommandDescription; //Field offset: 0x68
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x70
	private BattleModel _battleModel; //Field offset: 0x78
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x80
	private BattleScreenContent _battleScreenContent; //Field offset: 0x88
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x90
	private UpdaterPool _updaterPool; //Field offset: 0x98
	private TargetObjectView _currentTargetObjectView; //Field offset: 0xA0
	private IDisposableContent<LootObjectView> _currentViewContent; //Field offset: 0xA8
	private Action _disposeLootObjectContent; //Field offset: 0xB0
	private RegisterDisposable _registerDisposable; //Field offset: 0xB8

	public LocationRandomLootObjectViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	private void CreateLootObject(LootObjectItemDescription lootObjectItemDescription) { }

	protected virtual void Dispose() { }

	private void DisposeLootObject() { }

	private void DisposeLootObjectContent() { }

	public LocationRandomLootObjectViewUpdater Init(RandomLootObjectModel randomLootObjectModel, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ScopesLoadingModel scopesLoadingModel, UpdaterPool updaterPool) { }

	protected virtual void OnUpdate() { }

	private void ReleaseView() { }

	public override void Stop() { }

	private void UpdateItem() { }

}

