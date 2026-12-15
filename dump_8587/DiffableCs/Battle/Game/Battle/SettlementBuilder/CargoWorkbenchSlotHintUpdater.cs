namespace Game.Battle.SettlementBuilder;

public class CargoWorkbenchSlotHintUpdater : UpdaterPoolItem, IUpdater
{
	private TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x20
	private ICargoWorkbenchSlotModel _slotModel; //Field offset: 0x28
	private ITargetObject _targetObject; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public CargoWorkbenchSlotHintUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoWorkbenchSlotHintUpdater Init(ICargoWorkbenchSlotModel slotModel, TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject) { }

	protected virtual void OnUpdate() { }

}

