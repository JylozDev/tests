namespace Game.Battle.Entities.Cargo.Updaters;

public class CargoPositionViewUpdater : UpdaterPoolItem, IUpdater
{
	private const float _antiXZFightDispersion = 0,1; //Field offset: 0x0
	private const float _antiYFightDispersion = 0,02; //Field offset: 0x0
	private const uint _randomSeed = 791523; //Field offset: 0x0
	private const float _eps = 0,001; //Field offset: 0x0
	private IPositionModel _positionModel; //Field offset: 0x20
	private CargoSlotView _slot; //Field offset: 0x28
	private Quaternion _rotation; //Field offset: 0x30
	private Vector3 _dispersion; //Field offset: 0x40
	private Vector3 _position; //Field offset: 0x4C

	public CargoPositionViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private static Vector3 GetRandomDispersion(int entityId) { }

	public CargoPositionViewUpdater Init(IPositionModel positionModel, int entityId, int rySector, CargoSlotView slot) { }

	public CargoPositionViewUpdater Init(IPositionModel positionModel, Quaternion rotation, Vector3 dispersion, CargoSlotView slot) { }

	protected virtual void OnUpdate() { }

}

