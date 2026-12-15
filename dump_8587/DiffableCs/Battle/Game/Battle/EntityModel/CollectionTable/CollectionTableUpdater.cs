namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public IPrimitiveModel<Boolean> upgradeSlot; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <Init>b__0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public CollectionTableUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CollectionTableUpdater Init(ICollectionTableModel collectionModel, GlobalModel globalModel, BattleModel battleModel, CrouchStandUpModel crouchStandUpModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, CollectionTableView view, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

