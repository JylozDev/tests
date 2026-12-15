namespace Game.Battle.LootDialog.Updaters;

public class ResetDialogByBreachUpdater : UpdaterPoolItem, IUpdater
{
	private IScreenModel _dialogModel; //Field offset: 0x20
	private BreachStateEntityModel _breachStateEntityModel; //Field offset: 0x28

	public ResetDialogByBreachUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ResetDialogByBreachUpdater Init(IScreenModel dialogModel, BreachStateEntityModel breachStateEntityModel) { }

	protected virtual void OnUpdate() { }

}

