namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableRewardUpdater : UpdaterPoolItem, IUpdater
{
	private CollectionTableRewardModel _collectionRewardModel; //Field offset: 0x20
	private CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x28
	private ITargetSubsystem _targetSubsystem; //Field offset: 0x30
	private BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private Transform _cargoParent; //Field offset: 0x40
	private ICollectionTableModel _collectionModel; //Field offset: 0x48
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x50
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x58
	private GlobalModel _globalModel; //Field offset: 0x60
	private BattleModel _battleModel; //Field offset: 0x68
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x70
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x78
	private bool _hasCargo; //Field offset: 0x80
	private IRegisterDisposable _disposable; //Field offset: 0x88
	private CargoViewDescription _cargoViewDescription; //Field offset: 0x90
	private bool _isInitialized; //Field offset: 0x98
	private IDisposableContent<CargoSlotView> _slotContent; //Field offset: 0xA0
	private IDisposableContent<CargoView> _content; //Field offset: 0xA8

	public CollectionTableRewardUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateCargo() { }

	protected virtual void Dispose() { }

	private void DisposeCargo() { }

	public CollectionTableRewardUpdater Init(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, CollectionTableRewardModel collectionRewardModel, CrouchStandUpModel crouchStandUpModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, Transform cargoParent, ICollectionTableModel collectionModel) { }

	protected virtual void OnUpdate() { }

}

