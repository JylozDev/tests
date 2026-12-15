namespace Game.Global.Party;

public class PartyMemberPanelViewUpdater : IUpdater
{
	private readonly PartyMemberModel _memberModel; //Field offset: 0x10
	private readonly PartyMemberPanelView _uiView; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x30
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x38
	private readonly DeviceId _deviceId; //Field offset: 0x40
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x48
	private readonly bool _isInBattle; //Field offset: 0x50
	private readonly Text<String> _settlementName; //Field offset: 0x58
	private readonly Text<LocalizedString, String> _settlementDefaultName; //Field offset: 0x60
	private readonly IChangeBufferValue<Boolean> _streamerMode; //Field offset: 0x68
	private readonly string _hiddenInfo; //Field offset: 0x70
	private long _startTs; //Field offset: 0x78
	private int _siblingIndex; //Field offset: 0x80
	private Nullable<Boolean> _isExist; //Field offset: 0x84

	public PartyMemberPanelViewUpdater(GlobalModel globalModel, PartyMemberModel memberModel, PartyMemberPanelView uiView, PartyModel partyModel, INow now, GlobalScreenContent globalScreenContent, bool isInBattle) { }

	private IText GetLocationName() { }

	private PartyViewType GetState() { }

	private bool ShouldDrawMember() { }

	public override void Update() { }

	private void UpdateActive() { }

	private void UpdateCheckStatus() { }

	private void UpdateColor() { }

	private void UpdateLeader() { }

	private void UpdateNickname() { }

	private void UpdateViewType() { }

}

