namespace Game.Battle.LootDialog.Updaters;

public class ResetDialogByRepairedUpdater : UpdaterPoolItem, IUpdater
{
	private int _entityId; //Field offset: 0x20
	private BattleModel _battleModel; //Field offset: 0x28
	private IScreenModel _dialogModel; //Field offset: 0x30
	private BreachStateEntityModel _breachStateEntityModel; //Field offset: 0x38

	public ResetDialogByRepairedUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ResetDialogByRepairedUpdater Init(int entityId, BattleModel battleModel, IScreenModel dialogModel, BreachStateEntityModel breachStateEntityModel) { }

	protected virtual void OnUpdate() { }

}

