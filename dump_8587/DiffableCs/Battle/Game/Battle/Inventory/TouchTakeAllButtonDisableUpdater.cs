namespace Game.Battle.Inventory;

public class TouchTakeAllButtonDisableUpdater : UpdaterPoolItem, IUpdater
{
	private BusySlotsModel _busySlotsModel; //Field offset: 0x20
	private IRevealContainerModel _revealContainerModel; //Field offset: 0x28
	private CompositeButtonView _takeAllCompositeButton; //Field offset: 0x30
	private bool _isEnabled; //Field offset: 0x38

	public TouchTakeAllButtonDisableUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TouchTakeAllButtonDisableUpdater Init(BusySlotsModel busySlotsModel, IRevealContainerModel revealContainerModel, CompositeButtonView takeAllCompositeButton) { }

	protected virtual void OnUpdate() { }

	private void SetEnabled(bool isEnabled) { }

}

