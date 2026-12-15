namespace Models.Data;

public class UserCommonPartData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CodexDescription, CodexEntryData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal CodexEntryData <.ctor>b__0_0(CodexDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Nickname>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRegisteringPublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsUnbindingPublicId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <NewNickname>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RenameCooldownEndTs>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TimestampData <CreationTs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsJoiningRegion>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLeavingRegion>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<RegionClusterDescription> <Region>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly CustomizationData <Customization>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly OwnedCharacterSkinsData <OwnedCharacterSkins>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly PlayerVehiclesData <Vehicles>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CryptoCoins>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly BattlePassPointsData <BattlePassPoints>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly BattlePassesData <BattlePasses>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly EmotionsData <Emotions>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly WeaponSkinsData <WeaponSkins>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly PrivateChatUsersData <ChatUsers>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly BlacklistData <Blacklist>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly TattoosData <Tattoos>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ImprisonmentYears>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClaimedImprisonmentYears>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly ReferenceMapData<CodexDescription, CodexEntryData> <Codex>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<PrivateChatFilterDescription> <PrivateChatFilter>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <BanEndTs>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<BanReasonDescription> <BanReason>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <VipEndTs>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <BeforePrisonRealmId>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly RealmNameData <BeforePrisonRealmName>k__BackingField; //Field offset: 0x108

	public IPrimitiveData<Int64> BanEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<BanReasonDescription> BanReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassesData BattlePasses
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattlePassPointsData BattlePassPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> BeforePrisonRealmId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmNameData BeforePrisonRealmName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlacklistData Blacklist
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrivateChatUsersData ChatUsers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ClaimedImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<CodexDescription, CodexEntryData> Codex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimestampData CreationTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> CryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CustomizationData Customization
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EmotionsData Emotions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsJoiningRegion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsLeavingRegion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsRegisteringPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsUnbindingPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> NewNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OwnedCharacterSkinsData OwnedCharacterSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<PrivateChatFilterDescription> PrivateChatFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RegionClusterDescription> Region
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> RenameCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TattoosData Tattoos
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerVehiclesData Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> VipEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponSkinsData WeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UserCommonPartData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_BanEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<BanReasonDescription> get_BanReason() { }

	[CompilerGenerated]
	public BattlePassesData get_BattlePasses() { }

	[CompilerGenerated]
	public BattlePassPointsData get_BattlePassPoints() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_BeforePrisonRealmId() { }

	[CompilerGenerated]
	public RealmNameData get_BeforePrisonRealmName() { }

	[CompilerGenerated]
	public BlacklistData get_Blacklist() { }

	[CompilerGenerated]
	public PrivateChatUsersData get_ChatUsers() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClaimedImprisonmentYears() { }

	[CompilerGenerated]
	public ReferenceMapData<CodexDescription, CodexEntryData> get_Codex() { }

	[CompilerGenerated]
	public TimestampData get_CreationTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CryptoCoins() { }

	[CompilerGenerated]
	public CustomizationData get_Customization() { }

	[CompilerGenerated]
	public EmotionsData get_Emotions() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ImprisonmentYears() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsJoiningRegion() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLeavingRegion() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRegisteringPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsUnbindingPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_NewNickname() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Nickname() { }

	[CompilerGenerated]
	public OwnedCharacterSkinsData get_OwnedCharacterSkins() { }

	[CompilerGenerated]
	public IPrimitiveData<PrivateChatFilterDescription> get_PrivateChatFilter() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<RegionClusterDescription> get_Region() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RenameCooldownEndTs() { }

	[CompilerGenerated]
	public TattoosData get_Tattoos() { }

	[CompilerGenerated]
	public PlayerVehiclesData get_Vehicles() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_VipEndTs() { }

	[CompilerGenerated]
	public WeaponSkinsData get_WeaponSkins() { }

}

