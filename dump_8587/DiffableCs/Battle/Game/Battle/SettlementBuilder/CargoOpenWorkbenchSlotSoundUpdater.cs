namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchSlotSoundUpdater : UpdaterPoolItem, IUpdater
{
	private const long MaxPlacingSoundTimeOffset = 200; //Field offset: 0x0
	private ICargoWorkbenchSlotModel _slotModel; //Field offset: 0x20
	private SoundEmitter _soundEmitter; //Field offset: 0x28
	private Transform _parentTransform; //Field offset: 0x30
	private CargoOpenWorkbenchViewDescriptions _workbenchViewDescriptions; //Field offset: 0x38
	private INow _now; //Field offset: 0x40
	private IRegisterDisposable _registerDisposable; //Field offset: 0x48
	private bool _isOpening; //Field offset: 0x50

	public CargoOpenWorkbenchSlotSoundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoOpenWorkbenchSlotSoundUpdater Init(ICargoWorkbenchSlotModel slotModel, long openTime, SoundEmitter soundEmitter, Transform parentTransform, CargoOpenWorkbenchViewDescriptions workbenchViewDescriptions, INow now) { }

	protected virtual void OnUpdate() { }

}

