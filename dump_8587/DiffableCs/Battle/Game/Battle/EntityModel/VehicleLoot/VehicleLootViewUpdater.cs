namespace Game.Battle.EntityModel.VehicleLoot;

public class VehicleLootViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public VehicleLootViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleLootViewUpdater Init(VehicleLootEntityModel model, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, VehicleLootView view, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

