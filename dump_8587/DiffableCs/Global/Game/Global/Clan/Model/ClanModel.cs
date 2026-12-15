namespace Game.Global.Clan.Model;

public class ClanModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<ClanLogSlotDescription, ByteArrayData>, ClanLogSlotDescription> <>9__14_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<ClanMemberSlotDescription, ClanMemberData>, ClanMemberSlotDescription> <>9__14_2; //Field offset: 0x10
		public static Func<KeyValuePair`2<ClanInviteSlotDescription, RegionUserClanInviteData>, ClanInviteSlotDescription> <>9__14_4; //Field offset: 0x18
		public static Func<KeyValuePair`2<ClanInviteSlotDescription, RegionUserClanInviteData>, ClanInviteModel> <>9__14_5; //Field offset: 0x20
		public static Func<KeyValuePair`2<UserClanRequestSlotDescription, RegionUserClanRequestData>, UserClanRequestSlotDescription> <>9__14_6; //Field offset: 0x28
		public static Func<KeyValuePair`2<UserClanRequestSlotDescription, RegionUserClanRequestData>, UserClanRequestModel> <>9__14_7; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal ClanLogSlotDescription <.ctor>b__14_0(KeyValuePair<ClanLogSlotDescription, ByteArrayData> pair) { }

		internal ClanMemberSlotDescription <.ctor>b__14_2(KeyValuePair<ClanMemberSlotDescription, ClanMemberData> member) { }

		internal ClanInviteSlotDescription <.ctor>b__14_4(KeyValuePair<ClanInviteSlotDescription, RegionUserClanInviteData> invite) { }

		internal ClanInviteModel <.ctor>b__14_5(KeyValuePair<ClanInviteSlotDescription, RegionUserClanInviteData> invite) { }

		internal UserClanRequestSlotDescription <.ctor>b__14_6(KeyValuePair<UserClanRequestSlotDescription, RegionUserClanRequestData> request) { }

		internal UserClanRequestModel <.ctor>b__14_7(KeyValuePair<UserClanRequestSlotDescription, RegionUserClanRequestData> request) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public RegionUserClientData regionUserData; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal ClanMemberModel <.ctor>b__3(KeyValuePair<ClanMemberSlotDescription, ClanMemberData> member) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		public ClanLogSerializer clanLogSerializer; //Field offset: 0x10

		public <>c__DisplayClass14_1() { }

		internal ClanLogModel <.ctor>b__1(KeyValuePair<ClanLogSlotDescription, ByteArrayData> pair) { }

	}

	public readonly ReadOnlyDictionaryNonAlloc<ProtectionContext, ClanBattleBetModel> BattleBets; //Field offset: 0x10
	public readonly ReadOnlyDictionaryNonAlloc<ProtectionContext, ClanBattleAppointmentModel> BattleAppointments; //Field offset: 0x18
	public readonly ReadOnlyDictionaryNonAlloc<ClanConquestObjectTypeDescription, ClanBattleAppointmentModel> BusinessAppointments; //Field offset: 0x20
	public readonly ReadOnlyDictionaryNonAlloc<SectorDescription, ClanBattleAppointmentModel> SectorAppointments; //Field offset: 0x28
	private readonly ClanData _clanData; //Field offset: 0x30
	private readonly IPrimitiveData<Int64> _regionTsOffset; //Field offset: 0x38
	private readonly IPrimitiveData<Boolean> _isClanDataActual; //Field offset: 0x40
	private readonly IPrimitiveData<Int64> _availableForJoinClansListUpdateTs; //Field offset: 0x48
	private readonly IPrimitiveData<Int32> _coinData; //Field offset: 0x50
	private readonly IPrimitiveData<ClanLogSlotDescription> _lastLogSlot; //Field offset: 0x58
	private readonly ClanBattleBetProcessModel<ClanConquestObjectTypeDescription> _betProcessModel; //Field offset: 0x60
	public readonly RegionUserClanModel RegionUserClanModel; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ClanSearchExpiringResourceModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ChangeStartOffsetIndexExpiringResource>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly ExpiringResourceModel <ClanBattleBetExpiringResource>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<ClanMemberSlotDescription, ClanMemberModel> <Members>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Dictionary<Int32, ClanRequestModel> <Requests>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<ClanInviteSlotDescription, ClanInviteModel> <Invites>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<UserClanRequestSlotDescription, UserClanRequestModel> <UserClanRequests>k__BackingField; //Field offset: 0xA0
	public string AddingClanBattleBetError; //Field offset: 0xA8
	public string RemovingClanBattleBetError; //Field offset: 0xB0
	[CompilerGenerated]
	private ClanMemberModel <PlayerAsClanMember>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private ClanMemberModel <ClanLeader>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly Dictionary<Int64, ClanMemberModel> <ActualClanMemberModels>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> <OwnedClanConquestObjects>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IOwnedClanConquestItemsModel<SectorDescription> <OwnedClanConquestSectors>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly Dictionary<ClanLogSlotDescription, ClanLogModel> <Logs>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly ClanConquestItemsRewardModel <ClanConquestItemsRewardModel>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly SystemChatMessageSource <ClanLogsSource>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly HashSet<ClanBattleAppointmentModel> <ChatPostedAppointments>k__BackingField; //Field offset: 0xF8

	public Dictionary<Int64, ClanMemberModel> ActualClanMemberModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Announcement
	{
		 get { } //Length: 82
	}

	public long AvailableForJoinClansListUpdateTs
	{
		 get { } //Length: 70
	}

	public bool CanPerformClanActions
	{
		 get { } //Length: 64
	}

	public bool CanPerformNotInClanActions
	{
		 get { } //Length: 29
	}

	public long ChangeEmblemCooldownEndTs
	{
		 get { } //Length: 82
	}

	public ExpiringResourceModel ChangeStartOffsetIndexExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChatMessagesData ChatData
	{
		 get { } //Length: 30
	}

	public HashSet<ClanBattleAppointmentModel> ChatPostedAppointments
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel ClanBattleBetExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanConquestItemsRewardModel ClanConquestItemsRewardModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ClanId
	{
		 get { } //Length: 29
	}

	public ClanMemberModel ClanLeader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SystemChatMessageSource ClanLogsSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ExpiringResourceModel ClanSearchExpiringResourceModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Coins
	{
		 get { } //Length: 70
	}

	public long CreateClanCooldownTs
	{
		 get { } //Length: 29
	}

	public string Description
	{
		 get { } //Length: 82
	}

	public ClanEmblemDescription Emblem
	{
		 get { } //Length: 79
	}

	public ClanEnterTypeDescription EnterType
	{
		 get { } //Length: 79
	}

	public bool HasClan
	{
		 get { } //Length: 308
	}

	public ReadOnlyDictionaryNonAlloc<ClanInviteSlotDescription, ClanInviteModel> Invites
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsAddingClanBattleBet
	{
		 get { } //Length: 68
	}

	public bool IsRemovingClanBattleBet
	{
		 get { } //Length: 68
	}

	public bool IsRequestingClan
	{
		 get { } //Length: 29
	}

	public long JoinClanCooldownTs
	{
		 get { } //Length: 29
	}

	public ClanLanguageDescription Language
	{
		 get { } //Length: 79
	}

	public ClanLogSlotDescription LastLogSlot
	{
		 get { } //Length: 181
	}

	public Dictionary<ClanLogSlotDescription, ClanLogModel> Logs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReadOnlyDictionaryNonAlloc<ClanMemberSlotDescription, ClanMemberModel> Members
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 29
	}

	public IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> OwnedClanConquestObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IOwnedClanConquestItemsModel<SectorDescription> OwnedClanConquestSectors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanMemberModel PlayerAsClanMember
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public long RegionTsOffset
	{
		 get { } //Length: 70
	}

	public Dictionary<Int32, ClanRequestModel> Requests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Tag
	{
		 get { } //Length: 29
	}

	public ReadOnlyDictionaryNonAlloc<UserClanRequestSlotDescription, UserClanRequestModel> UserClanRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanModel(RegionUserClientData regionUserData) { }

	public int CalculateCashAmount() { }

	[CompilerGenerated]
	public Dictionary<Int64, ClanMemberModel> get_ActualClanMemberModels() { }

	public string get_Announcement() { }

	public long get_AvailableForJoinClansListUpdateTs() { }

	public bool get_CanPerformClanActions() { }

	public bool get_CanPerformNotInClanActions() { }

	public long get_ChangeEmblemCooldownEndTs() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ChangeStartOffsetIndexExpiringResource() { }

	public ChatMessagesData get_ChatData() { }

	[CompilerGenerated]
	public HashSet<ClanBattleAppointmentModel> get_ChatPostedAppointments() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ClanBattleBetExpiringResource() { }

	[CompilerGenerated]
	public ClanConquestItemsRewardModel get_ClanConquestItemsRewardModel() { }

	public string get_ClanId() { }

	[CompilerGenerated]
	public ClanMemberModel get_ClanLeader() { }

	[CompilerGenerated]
	public SystemChatMessageSource get_ClanLogsSource() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_ClanSearchExpiringResourceModel() { }

	public int get_Coins() { }

	public long get_CreateClanCooldownTs() { }

	public string get_Description() { }

	public ClanEmblemDescription get_Emblem() { }

	public ClanEnterTypeDescription get_EnterType() { }

	public bool get_HasClan() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<ClanInviteSlotDescription, ClanInviteModel> get_Invites() { }

	public bool get_IsAddingClanBattleBet() { }

	public bool get_IsRemovingClanBattleBet() { }

	public bool get_IsRequestingClan() { }

	public long get_JoinClanCooldownTs() { }

	public ClanLanguageDescription get_Language() { }

	public ClanLogSlotDescription get_LastLogSlot() { }

	[CompilerGenerated]
	public Dictionary<ClanLogSlotDescription, ClanLogModel> get_Logs() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<ClanMemberSlotDescription, ClanMemberModel> get_Members() { }

	public string get_Name() { }

	[CompilerGenerated]
	public IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> get_OwnedClanConquestObjects() { }

	[CompilerGenerated]
	public IOwnedClanConquestItemsModel<SectorDescription> get_OwnedClanConquestSectors() { }

	[CompilerGenerated]
	public ClanMemberModel get_PlayerAsClanMember() { }

	public long get_RegionTsOffset() { }

	[CompilerGenerated]
	public Dictionary<Int32, ClanRequestModel> get_Requests() { }

	public string get_Tag() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<UserClanRequestSlotDescription, UserClanRequestModel> get_UserClanRequests() { }

	public bool HasMember(long publicId) { }

	public bool IsAnyAppointmentWithPreparePhase(long now) { }

	[CompilerGenerated]
	public void set_ClanLeader(ClanMemberModel value) { }

	[CompilerGenerated]
	public void set_PlayerAsClanMember(ClanMemberModel value) { }

}

