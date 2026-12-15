namespace Game.Battle.Entities.VehicleLoot;

public class VehicleLootModelUpdater : UpdaterPoolItem, IUpdater
{
	private VehicleLootClientModel _client; //Field offset: 0x20
	private readonly List<IUpdater> _noDataUpdaters; //Field offset: 0x28
	private readonly List<IUpdater> _dataUpdaters; //Field offset: 0x30

	public VehicleLootModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleLootModelUpdater Init(VehicleLootEntityModel entityModel, IDataTickModel dataTickModel, TimeModel time, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

