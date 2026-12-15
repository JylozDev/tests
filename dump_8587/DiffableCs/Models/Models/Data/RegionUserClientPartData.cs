namespace Models.Data;

public class RegionUserClientPartData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanInviteSlotDescription, RegionUserClanInviteData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal RegionUserClanInviteData <.ctor>b__0_0(ClanInviteSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RegionTsOffset>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CustomizationVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasGlobalMapVehicle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly RegionUserBattleRoomData <BattleRoomData>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly BattleConnectionData <BattleConnectionData>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRequesting>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly RegionUserPartyData <UserParty>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly PartyData <Party>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRequestingClan>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ClanData <Clan>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsClanDataActual>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ReferenceMapData<ClanInviteSlotDescription, RegionUserClanInviteData> <ClanInvites>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <AvailableForJoinClansListUpdateTs>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsClanSearchRequest>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ClanSearchRequestTs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClanSearchRequestAmount>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GetConquestSectorsCooldownEndTs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SettlementVehicleLootLifetimeEndTs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsMainMenuExit>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SendMessageInChatExpiringResourceTs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SendMessageInChatExpiringResourceAmount>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SendMessageInRealmChatExpiringResourceTs>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SendMessageInRealmChatExpiringResourceAmount>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GetClanInfoExpiringResourceTs>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <GetClanInfoExpiringResourceAmount>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsClanBattleFound>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<PlatformDescription> <Platform>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SettlementConnectionExpiringResourceTs>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SettlementConnectionExpiringResourceAmount>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ShooterConnectionExpiringResourceTs>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ShooterConnectionExpiringResourceAmount>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RealmsListExpiringResourceTs>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <RealmsListExpiringResourceAmount>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SearchRealmByIdExpiringResourceTs>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SearchRealmByIdExpiringResourceAmount>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRealmInfoSubscribed>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <EOSIsRequesting>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EOSSetProductUserIdCooldownEndTs>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly ReportsData <Reports>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <MailboxLastChangeTs>k__BackingField; //Field offset: 0x158

	public IPrimitiveData<Int64> AvailableForJoinClansListUpdateTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleConnectionData BattleConnectionData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserBattleRoomData BattleRoomData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanData Clan
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<ClanInviteSlotDescription, RegionUserClanInviteData> ClanInvites
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> ClanSearchRequestAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ClanSearchRequestTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> CustomizationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> EOSIsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> EOSSetProductUserIdCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> GetClanInfoExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> GetClanInfoExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> GetConquestSectorsCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HasGlobalMapVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsClanBattleFound
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsClanDataActual
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsClanSearchRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsMainMenuExit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsRealmInfoSubscribed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsRequestingClan
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> MailboxLastChangeTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyData Party
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<PlatformDescription> Platform
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> RealmsListExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> RealmsListExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> RegionTsOffset
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReportsData Reports
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> SearchRealmByIdExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SearchRealmByIdExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> SendMessageInChatExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SendMessageInChatExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> SendMessageInRealmChatExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SendMessageInRealmChatExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> SettlementConnectionExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SettlementConnectionExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SettlementVehicleLootLifetimeEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ShooterConnectionExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ShooterConnectionExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserPartyData UserParty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserClientPartData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_AvailableForJoinClansListUpdateTs() { }

	[CompilerGenerated]
	public BattleConnectionData get_BattleConnectionData() { }

	[CompilerGenerated]
	public RegionUserBattleRoomData get_BattleRoomData() { }

	[CompilerGenerated]
	public ClanData get_Clan() { }

	[CompilerGenerated]
	public ReferenceMapData<ClanInviteSlotDescription, RegionUserClanInviteData> get_ClanInvites() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClanSearchRequestAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ClanSearchRequestTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CustomizationVersion() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_EOSIsRequesting() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EOSSetProductUserIdCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_GetClanInfoExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GetClanInfoExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GetConquestSectorsCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasGlobalMapVehicle() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsClanBattleFound() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsClanDataActual() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsClanSearchRequest() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsMainMenuExit() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRealmInfoSubscribed() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRequesting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRequestingClan() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_MailboxLastChangeTs() { }

	[CompilerGenerated]
	public PartyData get_Party() { }

	[CompilerGenerated]
	public IPrimitiveData<PlatformDescription> get_Platform() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_RealmsListExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RealmsListExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RegionTsOffset() { }

	[CompilerGenerated]
	public ReportsData get_Reports() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SearchRealmByIdExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SearchRealmByIdExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SendMessageInChatExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SendMessageInChatExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SendMessageInRealmChatExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SendMessageInRealmChatExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SettlementConnectionExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SettlementConnectionExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SettlementVehicleLootLifetimeEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ShooterConnectionExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ShooterConnectionExpiringResourceTs() { }

	[CompilerGenerated]
	public RegionUserPartyData get_UserParty() { }

}

