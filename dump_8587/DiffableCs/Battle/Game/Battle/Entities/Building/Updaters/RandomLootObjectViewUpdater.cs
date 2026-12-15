namespace Game.Battle.Entities.Building.Updaters;

public class RandomLootObjectViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20
	private RandomLootObjectModel _randomLootObjectModel; //Field offset: 0x28
	private LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x30
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x38
	private BattleInputModel _battleInputModel; //Field offset: 0x40
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x48
	private UseEntityCommandDescription _useEntityCommandDescription; //Field offset: 0x50
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x58
	private BattleModel _battleModel; //Field offset: 0x60
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x68
	private BattleScreenContent _battleScreenContent; //Field offset: 0x70
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x78
	private UpdaterPool _updaterPool; //Field offset: 0x80
	private RegisterDisposable _registerDisposable; //Field offset: 0x88
	private string _id; //Field offset: 0x90
	private LootObjectItemDescription _item; //Field offset: 0x98
	private LootObjectViewDescription _viewDescription; //Field offset: 0xA0
	private bool _isCreated; //Field offset: 0xA8
	private TargetObjectView _currentTargetObjectView; //Field offset: 0xB0
	private IDisposableContent<LootObjectView> _currentViewContent; //Field offset: 0xB8
	private Action _disposeLootObjectContent; //Field offset: 0xC0

	public RandomLootObjectViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	private void CreateLootObject(LootObjectItemDescription lootObjectItemDescription) { }

	protected virtual void Dispose() { }

	private void DisposeLootObject() { }

	private void DisposeLootObjectContent() { }

	public RandomLootObjectViewUpdater Init(RandomLootObjectModel randomLootObjectModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel, ScopesLoadingModel scopesLoadingModel, UpdaterPool updaterPool) { }

	protected virtual void OnUpdate() { }

	private void ReleaseView() { }

	public override void Stop() { }

	private void UpdateItem() { }

}

