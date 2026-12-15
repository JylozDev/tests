namespace Game.Battle.SettlementBuilder;

public class CargoWorkbenchCargoBreakVfxUpdater : UpdaterPoolItem, IUpdater
{
	private ICargoWorkbenchSlotModel _slot; //Field offset: 0x20
	private INow _now; //Field offset: 0x28
	private IDisposableContent<CargoBreakVfxView> _vfx; //Field offset: 0x30
	private CargoView _cargoView; //Field offset: 0x38
	private bool _isBreaking; //Field offset: 0x40

	public CargoWorkbenchCargoBreakVfxUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoWorkbenchCargoBreakVfxUpdater Init(ICargoWorkbenchSlotModel slot, IComponentInstantiateContent<CargoBreakVfxView> vfxTemplate, CargoView cargoView, INow now) { }

	protected virtual void OnUpdate() { }

}

