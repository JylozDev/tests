namespace Game.Global.Party;

public class PartyModel
{
	private readonly PartyData _partyData; //Field offset: 0x10
	private readonly Dictionary<PartyInviteSlotDescription, PartyInviteModel> _partyInviteModels; //Field offset: 0x18
	private readonly Dictionary<PartyInviteSlotDescription, PartyIncomingInviteModel> _partyIncomingInviteModels; //Field offset: 0x20
	private readonly Dictionary<PartyMemberSlotDescription, PartyMemberModel> _partyMemberModels; //Field offset: 0x28
	private readonly Dictionary<Int64, PartyInviteModel> _actualPartyInviteModels; //Field offset: 0x30
	private readonly Dictionary<Int64, PartyMemberModel> _actualPartyMemberModels; //Field offset: 0x38
	private readonly List<Int64> _actualMembersAddedOrderList; //Field offset: 0x40
	private readonly List<Int64> _removedMembers; //Field offset: 0x48
	private readonly IEnumerable<PartyMemberData> _emptyPartyMembers; //Field offset: 0x50
	private readonly RegionUserPartyData _regionUserPartyData; //Field offset: 0x58
	[CompilerGenerated]
	private bool <HasParty>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Dictionary<PartyInviteSlotDescription, PartyInviteModel> <PartyInviteModels>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Dictionary<PartyMemberSlotDescription, PartyMemberModel> <PartyMemberModels>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <IsAllMembersInRealm>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private bool <IsAllMembersNotInRealm>k__BackingField; //Field offset: 0x79
	[CompilerGenerated]
	private int <MembersInLocationCount>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private PartyMemberModel <PlayerPartyModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private long <BecomeRobberReadyCheckEndTs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private long <BecomeRobberReadyCheckEntityId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private long <CopRecruitingReadyCheckEndTs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly PartyVehiclesModel <Vehicles>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private SystemChatMessageSource <PartyLogsSource>k__BackingField; //Field offset: 0xA8
	public bool IsPlayerJoinPartyChatNotificationDuringThisSession; //Field offset: 0xB0

	public IReadOnlyList<Int64> ActualMembersAddedOrderList
	{
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Int64, PartyInviteModel> ActualPartyInviteModels
	{
		 get { } //Length: 5
	}

	public Dictionary<Int64, PartyMemberModel> ActualPartyMemberModels
	{
		 get { } //Length: 5
	}

	public BattleModeDescription BattleMode
	{
		 get { } //Length: 70
	}

	public private long BecomeRobberReadyCheckEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private long BecomeRobberReadyCheckEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ChatMessagesData ChatData
	{
		 get { } //Length: 27
	}

	public private long CopRecruitingReadyCheckEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool HasParty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsAllMembersInRealm
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsAllMembersNotInRealm
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsInParty
	{
		 get { } //Length: 86
	}

	public bool IsPartyEnter
	{
		 get { } //Length: 74
	}

	public bool IsPartyFull
	{
		 get { } //Length: 183
	}

	public bool IsPlayerLeader
	{
		 get { } //Length: 108
	}

	public bool IsReadyCheck
	{
		 get { } //Length: 79
	}

	public bool IsRequesting
	{
		 get { } //Length: 79
	}

	public bool IsSoloInParty
	{
		 get { } //Length: 89
	}

	public int MembersInLocationCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LocationDescription PartyEnterLocation
	{
		 get { } //Length: 70
	}

	public IReadOnlyDictionary<PartyInviteSlotDescription, PartyIncomingInviteModel> PartyIncomingInviteModels
	{
		 get { } //Length: 5
	}

	public Dictionary<PartyInviteSlotDescription, PartyInviteModel> PartyInviteModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private SystemChatMessageSource PartyLogsSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Dictionary<PartyMemberSlotDescription, PartyMemberModel> PartyMemberModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> PartyMembers
	{
		 get { } //Length: 27
	}

	public IEnumerable<PartyMemberData> PartyMembersData
	{
		 get { } //Length: 150
	}

	public PartyMemberModel PlayerPartyModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public long ReadyCheckEndTs
	{
		 get { } //Length: 79
	}

	public string ReadyCheckInitiatorNickname
	{
		 get { } //Length: 267
	}

	public SectorDescription SectorDescription
	{
		 get { } //Length: 70
	}

	public SettlementDescription SettlementDescription
	{
		 get { } //Length: 70
	}

	public PartyVehiclesModel Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyModel(PartyData partyData, RegionUserPartyData regionUserPartyData) { }

	public void AddActualInviteModel(PartyInviteModel inviteModel) { }

	public void AddActualMemberModel(PartyMemberModel memberModel) { }

	public void ClearActualModelDictionaries() { }

	public IReadOnlyList<Int64> get_ActualMembersAddedOrderList() { }

	public IReadOnlyDictionary<Int64, PartyInviteModel> get_ActualPartyInviteModels() { }

	public Dictionary<Int64, PartyMemberModel> get_ActualPartyMemberModels() { }

	public BattleModeDescription get_BattleMode() { }

	[CompilerGenerated]
	public long get_BecomeRobberReadyCheckEndTs() { }

	[CompilerGenerated]
	public long get_BecomeRobberReadyCheckEntityId() { }

	public ChatMessagesData get_ChatData() { }

	[CompilerGenerated]
	public long get_CopRecruitingReadyCheckEndTs() { }

	[CompilerGenerated]
	public bool get_HasParty() { }

	[CompilerGenerated]
	public bool get_IsAllMembersInRealm() { }

	[CompilerGenerated]
	public bool get_IsAllMembersNotInRealm() { }

	public bool get_IsInParty() { }

	public bool get_IsPartyEnter() { }

	public bool get_IsPartyFull() { }

	public bool get_IsPlayerLeader() { }

	public bool get_IsReadyCheck() { }

	public bool get_IsRequesting() { }

	public bool get_IsSoloInParty() { }

	[CompilerGenerated]
	public int get_MembersInLocationCount() { }

	public LocationDescription get_PartyEnterLocation() { }

	public IReadOnlyDictionary<PartyInviteSlotDescription, PartyIncomingInviteModel> get_PartyIncomingInviteModels() { }

	[CompilerGenerated]
	public Dictionary<PartyInviteSlotDescription, PartyInviteModel> get_PartyInviteModels() { }

	[CompilerGenerated]
	public SystemChatMessageSource get_PartyLogsSource() { }

	[CompilerGenerated]
	public Dictionary<PartyMemberSlotDescription, PartyMemberModel> get_PartyMemberModels() { }

	public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> get_PartyMembers() { }

	public IEnumerable<PartyMemberData> get_PartyMembersData() { }

	[CompilerGenerated]
	public PartyMemberModel get_PlayerPartyModel() { }

	public long get_ReadyCheckEndTs() { }

	public string get_ReadyCheckInitiatorNickname() { }

	public SectorDescription get_SectorDescription() { }

	public SettlementDescription get_SettlementDescription() { }

	[CompilerGenerated]
	public PartyVehiclesModel get_Vehicles() { }

	public int GetDisplayIndexOfPartyMember(long publicId) { }

	public bool IsPartyMember(long publicId) { }

	public bool IsTeammate(int entityId) { }

	[CompilerGenerated]
	private void set_BecomeRobberReadyCheckEndTs(long value) { }

	[CompilerGenerated]
	private void set_BecomeRobberReadyCheckEntityId(long value) { }

	[CompilerGenerated]
	private void set_CopRecruitingReadyCheckEndTs(long value) { }

	[CompilerGenerated]
	public void set_HasParty(bool value) { }

	[CompilerGenerated]
	public void set_IsAllMembersInRealm(bool value) { }

	[CompilerGenerated]
	public void set_IsAllMembersNotInRealm(bool value) { }

	[CompilerGenerated]
	public void set_MembersInLocationCount(int value) { }

	[CompilerGenerated]
	private void set_PartyLogsSource(SystemChatMessageSource value) { }

	[CompilerGenerated]
	public void set_PlayerPartyModel(PartyMemberModel value) { }

	public void SetBecomeRobberReadyCheckEndTs(long endTs, int entityId) { }

	public void SetCopRecruitingReadyCheckEndTs(long endTs) { }

	public void SetPlayerPartyData(PlayerPartyData playerPartyData) { }

	public void UpdateCurrentPartyOrder() { }

}

