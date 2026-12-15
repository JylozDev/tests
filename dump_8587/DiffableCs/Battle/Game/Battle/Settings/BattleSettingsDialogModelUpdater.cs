namespace Game.Battle.Settings;

public class BattleSettingsDialogModelUpdater : UpdaterPoolItem, IUpdater
{
	private SettingsDialogModel _dialogModel; //Field offset: 0x20
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private INow _now; //Field offset: 0x30

	public BattleSettingsDialogModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleSettingsDialogModelUpdater Init(SettingsDialogModel dialogModel, BattleModel battleModel) { }

	protected virtual void OnUpdate() { }

}

