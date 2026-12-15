namespace Game.Global.Party;

public class RealmPartyMemberPanelViewUpdater : IUpdater
{
	private readonly PartyMemberModel _memberModel; //Field offset: 0x10
	private readonly PartyMemberPanelView _uiView; //Field offset: 0x18
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x20
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x28
	private readonly Text<LocalizedString, String> _settlementDefaultName; //Field offset: 0x30
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x38
	private readonly Text<String> _settlementName; //Field offset: 0x40
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x48
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x50
	private readonly string _hiddenInfo; //Field offset: 0x58

	public RealmPartyMemberPanelViewUpdater(GlobalModel globalModel, PartyMemberModel memberModel, PartyMemberPanelView uiView, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

