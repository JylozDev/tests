namespace Game.Battle.Entities.Shelving;

public class ShelvingInventoryDialogUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private ShelvingsOpenModel _shelvingsOpenModel; //Field offset: 0x28
	private SelectedCargoModel _selectedCargoModel; //Field offset: 0x30
	private IDisposableContent<CargoCollectionDialogView> _disposableContent; //Field offset: 0x38
	private int _entityId; //Field offset: 0x40
	private RealmVersion _realmVersion; //Field offset: 0x44

	public ShelvingInventoryDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private bool HasAnyRewardBonus(CargoChargeWorkbenchTypeDescription workbenchType) { }

	public ShelvingInventoryDialogUpdater Init(Shelving currentInventoryModel, GlobalModel globalModel, BattleModel battleModel, List<IUpdater> mainInputUpdaters, BattleScreenContent battleScreenContent, Transform canvasParent, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void InitDisableRestrictedCellsModel(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel) { }

	protected virtual void OnUpdate() { }

}

