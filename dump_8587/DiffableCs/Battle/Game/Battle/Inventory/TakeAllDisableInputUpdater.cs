namespace Game.Battle.Inventory;

public class TakeAllDisableInputUpdater : UpdaterPoolItem, IUpdater
{
	private BusySlotsModel _busySlots; //Field offset: 0x20
	private IRevealContainerModel _revealContainerModel; //Field offset: 0x28
	private InputAction _takeAll; //Field offset: 0x30
	private bool _isEnabled; //Field offset: 0x38

	public TakeAllDisableInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TakeAllDisableInputUpdater Init(InputAction takeAll, BusySlotsModel busySlots, IRevealContainerModel revealContainerModel) { }

	protected virtual void OnUpdate() { }

	private void SetEnabled(bool isEnabled) { }

}

