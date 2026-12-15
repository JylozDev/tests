namespace Game.Global.SettingsDialog.Updaters;

public class VoiceChatIssuesUpdater : UpdaterPoolItem, IUpdater
{
	private EosGlobalModel _eosGlobalModel; //Field offset: 0x20
	private GameObject _error; //Field offset: 0x28

	public VoiceChatIssuesUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VoiceChatIssuesUpdater Init(EosGlobalModel eosGlobalModel, GameObject error) { }

	protected virtual void OnUpdate() { }

}

