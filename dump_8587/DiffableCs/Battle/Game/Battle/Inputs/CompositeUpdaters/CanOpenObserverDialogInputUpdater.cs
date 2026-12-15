namespace Game.Battle.Inputs.CompositeUpdaters;

public class CanOpenObserverDialogInputUpdater : UpdaterPoolItem, IUpdater
{
	private ObserverRequestModel _observerRequestModel; //Field offset: 0x20

	public CanOpenObserverDialogInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CanOpenObserverDialogInputUpdater Init(ObserverRequestModel observerRequestModel) { }

	protected virtual void OnUpdate() { }

}

