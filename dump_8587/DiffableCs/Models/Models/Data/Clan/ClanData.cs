namespace Models.Data.Clan;

public class ClanData : OptionCompositeData<RoomDataOption>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanMemberSlotDescription, ClanMemberData> <>9__0_0; //Field offset: 0x8
		public static Func<Int32, ClanRequestData> <>9__0_1; //Field offset: 0x10
		public static Func<Int32, PrivateIdData> <>9__0_2; //Field offset: 0x18
		public static Func<Int32, IPrimitiveData`1<String>> <>9__0_3; //Field offset: 0x20
		public static Func<Int32, IPrimitiveData`1<String>> <>9__0_4; //Field offset: 0x28
		public static Func<ClanConquestObjectTypeDescription, ClanBattleBetData> <>9__0_5; //Field offset: 0x30
		public static Func<ClanConquestObjectTypeDescription, ClanBattleAppointmentData> <>9__0_6; //Field offset: 0x38
		public static Func<ClanConquestObjectTypeDescription, IPrimitiveData`1<Int32>> <>9__0_7; //Field offset: 0x40
		public static Func<ClanLogSlotDescription, ByteArrayData> <>9__0_8; //Field offset: 0x48
		public static Func<SectorDescription, ClanBattleBetData> <>9__0_9; //Field offset: 0x50
		public static Func<SectorDescription, ClanBattleAppointmentData> <>9__0_10; //Field offset: 0x58
		public static Func<SectorDescription, OwnedClanConquestSectorData> <>9__0_11; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		internal ClanMemberData <.ctor>b__0_0(ClanMemberSlotDescription _) { }

		internal ClanRequestData <.ctor>b__0_1(int _) { }

		internal ClanBattleAppointmentData <.ctor>b__0_10(SectorDescription _) { }

		internal OwnedClanConquestSectorData <.ctor>b__0_11(SectorDescription _) { }

		internal PrivateIdData <.ctor>b__0_2(int _) { }

		internal IPrimitiveData<String> <.ctor>b__0_3(int _) { }

		internal IPrimitiveData<String> <.ctor>b__0_4(int _) { }

		internal ClanBattleBetData <.ctor>b__0_5(ClanConquestObjectTypeDescription _) { }

		internal ClanBattleAppointmentData <.ctor>b__0_6(ClanConquestObjectTypeDescription _) { }

		internal IPrimitiveData<Int32> <.ctor>b__0_7(ClanConquestObjectTypeDescription _) { }

		internal ByteArrayData <.ctor>b__0_8(ClanLogSlotDescription _) { }

		internal ClanBattleBetData <.ctor>b__0_9(SectorDescription _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ClanData data; //Field offset: 0x10
		public RoomDataOption option; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal ClanMemberData <.ctor>b__0(ClanMemberSlotDescription description) { }

	}

	[CompilerGenerated]
	private readonly MigrationVersionData <MigrationVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Tag>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <RealmId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RealmStartTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<RealmTypeDescription> <RealmType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<RealmVersion> <RealmVersion>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ReferenceMapData<ClanMemberSlotDescription, ClanMemberData> <Members>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanMemberSlotDescription> <LeaderSlot>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEnterTypeDescription> <EnterType>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanLanguageDescription> <Language>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEmblemDescription> <Emblem>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Description>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRemoving>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly DictionaryData<Int32, ClanRequestData> <Requests>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly DictionaryData<Int32, PrivateIdData> <RequestOwners>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Announcement>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly DictionaryData<Int32, IPrimitiveData`1<String>> <JoinConfirmations>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly DictionaryData<Int32, IPrimitiveData`1<String>> <LeaveConfirmations>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleBetData> <ObjectsClanBattleBets>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleAppointmentData> <ObjectsClanBattleAppointments>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData`1<Int32>> <OwnedClanConquestObjects>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Coins>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly ReferenceMapData<ClanLogSlotDescription, ByteArrayData> <Logs>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanLogSlotDescription> <LastLogsSlot>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly ClanBattleBetProcessData <ClanBattleBetProcess>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> <ChangeStartOffsetIndexObject>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <ChangeStartOffsetIndexSector>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ChangeStartOffsetIndex>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ClanBattleBetExpiringResourceTs>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClanBattleBetExpiringResourceAmount>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ChangeStartOffsetIndexExpiringResourceTs>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ChangeStartOffsetIndexExpiringResourceAmount>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly ReferenceMapData<SectorDescription, ClanBattleBetData> <SectorsClanBattleBets>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly ReferenceMapData<SectorDescription, ClanBattleAppointmentData> <SectorsClanBattleAppointments>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly DictionaryData<SectorDescription, OwnedClanConquestSectorData> <OwnedClanConquestSectors>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ChangeEmblemCooldownEndTs>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsChangingEmblem>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ConquestItemsTakeRewardsCooldownStartTs>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly ChatMessagesData <Chat>k__BackingField; //Field offset: 0x158

	public IPrimitiveData<String> Announcement
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ChangeEmblemCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ChangeStartOffsetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ChangeStartOffsetIndexExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ChangeStartOffsetIndexExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ClanConquestObjectTypeDescription> ChangeStartOffsetIndexObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SectorDescription> ChangeStartOffsetIndexSector
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChatMessagesData Chat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ClanBattleBetExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ClanBattleBetExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBattleBetProcessData ClanBattleBetProcess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> Coins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ConquestItemsTakeRewardsCooldownStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ClanEmblemDescription> Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanEnterTypeDescription> EnterType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsChangingEmblem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsRemoving
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<Int32, IPrimitiveData`1<String>> JoinConfirmations
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ClanLanguageDescription> Language
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanLogSlotDescription> LastLogsSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ClanMemberSlotDescription> LeaderSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, IPrimitiveData`1<String>> LeaveConfirmations
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<ClanLogSlotDescription, ByteArrayData> Logs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<ClanMemberSlotDescription, ClanMemberData> Members
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MigrationVersionData MigrationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleAppointmentData> ObjectsClanBattleAppointments
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleBetData> ObjectsClanBattleBets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData`1<Int32>> OwnedClanConquestObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<SectorDescription, OwnedClanConquestSectorData> OwnedClanConquestSectors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> RealmId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> RealmStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RealmTypeDescription> RealmType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RealmVersion> RealmVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, PrivateIdData> RequestOwners
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<Int32, ClanRequestData> Requests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<SectorDescription, ClanBattleAppointmentData> SectorsClanBattleAppointments
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<SectorDescription, ClanBattleBetData> SectorsClanBattleBets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> Tag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanData() { }

	public ClanData(ClanData data, RoomDataOption option) { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Announcement() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ChangeEmblemCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ChangeStartOffsetIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ChangeStartOffsetIndexExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ChangeStartOffsetIndexExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanConquestObjectTypeDescription> get_ChangeStartOffsetIndexObject() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_ChangeStartOffsetIndexSector() { }

	[CompilerGenerated]
	public ChatMessagesData get_Chat() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClanBattleBetExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ClanBattleBetExpiringResourceTs() { }

	[CompilerGenerated]
	public ClanBattleBetProcessData get_ClanBattleBetProcess() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Coins() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ConquestItemsTakeRewardsCooldownStartTs() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEmblemDescription> get_Emblem() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEnterTypeDescription> get_EnterType() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsChangingEmblem() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRemoving() { }

	[CompilerGenerated]
	public DictionaryData<Int32, IPrimitiveData`1<String>> get_JoinConfirmations() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanLanguageDescription> get_Language() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanLogSlotDescription> get_LastLogsSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanMemberSlotDescription> get_LeaderSlot() { }

	[CompilerGenerated]
	public DictionaryData<Int32, IPrimitiveData`1<String>> get_LeaveConfirmations() { }

	[CompilerGenerated]
	public ReferenceMapData<ClanLogSlotDescription, ByteArrayData> get_Logs() { }

	[CompilerGenerated]
	public ReferenceMapData<ClanMemberSlotDescription, ClanMemberData> get_Members() { }

	[CompilerGenerated]
	public MigrationVersionData get_MigrationVersion() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Name() { }

	[CompilerGenerated]
	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleAppointmentData> get_ObjectsClanBattleAppointments() { }

	[CompilerGenerated]
	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleBetData> get_ObjectsClanBattleBets() { }

	[CompilerGenerated]
	public DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData`1<Int32>> get_OwnedClanConquestObjects() { }

	[CompilerGenerated]
	public DictionaryData<SectorDescription, OwnedClanConquestSectorData> get_OwnedClanConquestSectors() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_RealmId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RealmStartTs() { }

	[CompilerGenerated]
	public IPrimitiveData<RealmTypeDescription> get_RealmType() { }

	[CompilerGenerated]
	public IPrimitiveData<RealmVersion> get_RealmVersion() { }

	[CompilerGenerated]
	public DictionaryData<Int32, PrivateIdData> get_RequestOwners() { }

	[CompilerGenerated]
	public DictionaryData<Int32, ClanRequestData> get_Requests() { }

	[CompilerGenerated]
	public ReferenceMapData<SectorDescription, ClanBattleAppointmentData> get_SectorsClanBattleAppointments() { }

	[CompilerGenerated]
	public ReferenceMapData<SectorDescription, ClanBattleBetData> get_SectorsClanBattleBets() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Tag() { }

}

