namespace Game.Realm.Map.InfoPanel;

public class RealmSelectionSoundUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x20
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x28
	private RealmSelection _selection; //Field offset: 0x30
	private bool _hasQuickAccessSelection; //Field offset: 0x38
	private bool _hasHiddenQuickAccessSelection; //Field offset: 0x39

	public RealmSelectionSoundUpdater(GlobalModel globalModel, RealmModel realmModel) { }

	public override void Update() { }

}

