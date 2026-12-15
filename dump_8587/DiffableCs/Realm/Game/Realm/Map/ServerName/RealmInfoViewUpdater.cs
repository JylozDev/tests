namespace Game.Realm.Map.ServerName;

public class RealmInfoViewUpdater : IUpdater
{
	private readonly RealmInfoView _view; //Field offset: 0x10
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x18
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x20
	private readonly Text _hiddenInfoLabel; //Field offset: 0x28
	private readonly string _realmId; //Field offset: 0x30
	private readonly string _realmName; //Field offset: 0x38
	private bool _isStreamerMode; //Field offset: 0x40

	public RealmInfoViewUpdater(GlobalModel globalModel, RealmInfoView view, GlobalScreenContent globalScreenContent) { }

	private void SetRealmInfo() { }

	public override void Update() { }

}

