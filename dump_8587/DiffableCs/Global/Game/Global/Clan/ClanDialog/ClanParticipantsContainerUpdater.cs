namespace Game.Global.Clan.ClanDialog;

public class ClanParticipantsContainerUpdater : IUpdater
{
	private class ClanComparer : IComparer<ClanMemberModel>
	{
		private const int _offlineOffset = 1000; //Field offset: 0x0

		public ClanComparer() { }

		public override int Compare(ClanMemberModel a, ClanMemberModel b) { }

		private int GetPriority(ClanMemberModel model) { }

	}

	private readonly ClanDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanParticipantsContainerView _view; //Field offset: 0x18
	private readonly IComponentInstantiateContent<ClanParticipantLineView> _clanParticipantLineContent; //Field offset: 0x20
	private readonly ClanRankViewDescriptions _clanRankViewDescriptions; //Field offset: 0x28
	private readonly ClanModel _clanModel; //Field offset: 0x30
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x38
	private readonly ClickableItemsModel<EnumValue`1<ClanMemberSlotDescription>> _participantsClickableModel; //Field offset: 0x40
	private readonly ClickableListModel _leaveClickableModel; //Field offset: 0x48
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x50
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x58
	private readonly ISetNow _serverNow; //Field offset: 0x60
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"content", "slot"})]
	private readonly List<ValueTuple`2<IDisposableContent`1<ClanParticipantLineView>, EnumValue`1<ClanMemberSlotDescription>>> _items; //Field offset: 0x68
	private Vector2 _wasContextPosition; //Field offset: 0x70
	private ClanMembersTabs _previousClanMembersTabsValue; //Field offset: 0x78
	private readonly ClanMemberModel[] _clanMemberModes; //Field offset: 0x80
	private readonly ClanComparer _clanComparer; //Field offset: 0x88
	private readonly List<IUpdater> _updaters; //Field offset: 0x90
	private readonly IUpdater _updater; //Field offset: 0x98
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0xA0
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0xA8
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0xB0
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0xB8

	public ClanParticipantsContainerUpdater(ClanDialogModel dialogModel, ClanParticipantsContainerView view, IComponentInstantiateContent<ClanParticipantLineView> clanParticipantLineContent, IRegisterDisposable registerDisposable, GlobalModel globalModel, ClickableItemsModel<EnumValue`1<ClanMemberSlotDescription>> participantsClickableModel, ClickableListModel leaveClickableModel, GlobalScreenContent globalScreenContent) { }

	[CompilerGenerated]
	private void <.ctor>b__22_0() { }

	public override void Update() { }

	private void UpdateClanMembers() { }

	private void UpdatePosition(ClanParticipantLineView participantForContext) { }

}

