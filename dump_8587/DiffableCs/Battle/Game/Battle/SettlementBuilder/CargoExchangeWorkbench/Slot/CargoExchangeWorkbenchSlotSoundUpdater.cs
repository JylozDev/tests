namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench.Slot;

public class CargoExchangeWorkbenchSlotSoundUpdater : UpdaterPoolItem, IUpdater
{
	private const long MaxPlacingSoundTimeOffset = 200; //Field offset: 0x0
	private CargoExchangeWorkbenchSlotModel _model; //Field offset: 0x20
	private SoundEmitter _soundEmitter; //Field offset: 0x28
	private Vector3 _parentPosition; //Field offset: 0x30
	private CargoExchangeWorkbenchViewDescriptions _workbenchViewDescriptions; //Field offset: 0x40
	private INow _now; //Field offset: 0x48
	private bool _exchanging; //Field offset: 0x50

	public CargoExchangeWorkbenchSlotSoundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoExchangeWorkbenchSlotSoundUpdater Init(CargoExchangeWorkbenchSlotModel model, SoundEmitter soundEmitter, Vector3 parentPosition, CargoExchangeWorkbenchViewDescriptions workbenchViewDescriptions, INow now) { }

	protected virtual void OnUpdate() { }

}

