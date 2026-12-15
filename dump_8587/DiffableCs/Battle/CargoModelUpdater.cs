//Type is in global namespace

public class CargoModelUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _noDataUpdaters; //Field offset: 0x20
	private readonly List<IUpdater> _dataUpdaters; //Field offset: 0x28
	private CargoClientModel _client; //Field offset: 0x30

	public CargoModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoModelUpdater Init(CargoEntityModel entityModel, IDataTickModel dataTickModel, TimeModel time, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

