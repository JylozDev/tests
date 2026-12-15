namespace Game.Battle.Inventory;

public class InventoryCloseOnInteractableObjectUpdater : UpdaterPoolItem, IUpdater
{
	private InteractableObjectOpenedModel _model; //Field offset: 0x20
	private ScreenModel _dialogModel; //Field offset: 0x28
	private bool _isOpened; //Field offset: 0x30

	public InventoryCloseOnInteractableObjectUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCloseOnInteractableObjectUpdater Init(InteractableObjectOpenedModel model, ScreenModel dialogModel) { }

	protected virtual void OnUpdate() { }

}

