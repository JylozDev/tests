namespace Game.Battle.Entities.VehicleLoot;

public class VehicleLootPositionViewUpdater : UpdaterPoolItem, IUpdater
{
	private const float _eps = 0,001; //Field offset: 0x0
	private IPositionModel _positionModel; //Field offset: 0x20
	private VehicleLootView _view; //Field offset: 0x28
	private Vector3 _position; //Field offset: 0x30

	public VehicleLootPositionViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleLootPositionViewUpdater Init(IPositionModel positionModel, VehicleLootView view) { }

	protected virtual void OnUpdate() { }

}

