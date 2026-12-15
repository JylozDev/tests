namespace Game.Battle.EntityModel.Loot;

public class LootEntityViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x28
	private CharacterBagViewDescription _bagViewDescription; //Field offset: 0x30
	private LootEntityView _lootEntityView; //Field offset: 0x38
	private bool _isCustomized; //Field offset: 0x40

	public LootEntityViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootEntityViewUpdater Init(LootEntityModel entityModel, LootEntityView lootEntityView, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, ITargetSubsystem targetSubsystem, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

