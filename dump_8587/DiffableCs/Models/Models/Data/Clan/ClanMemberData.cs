namespace Models.Data.Clan;

public class ClanMemberData : OptionCompositeData<RoomDataOption>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SettlementAddressData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal SettlementAddressData <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<String> <PrivateId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Name>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanRankDescription> <Rank>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastOnlineTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsOnline>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<BattleModeDescription> <BattleMode>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<LocationDescription> <Location>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <Sector>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<SettlementDescription> <Settlement>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <TransactionCoinsNumber>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ListData<SettlementAddressData> <OwnedSettlements>k__BackingField; //Field offset: 0x78

	public IPrimitiveData<BattleModeDescription> BattleMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsOnline
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastOnlineTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<LocationDescription> Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ListData<SettlementAddressData> OwnedSettlements
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> PrivateId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanRankDescription> Rank
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<SectorDescription> Sector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<SettlementDescription> Settlement
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> TransactionCoinsNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanMemberData() { }

	public ClanMemberData(ClanMemberData data, RoomDataOption option) { }

	[CompilerGenerated]
	public IPrimitiveData<BattleModeDescription> get_BattleMode() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsOnline() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastOnlineTs() { }

	[CompilerGenerated]
	public IPrimitiveData<LocationDescription> get_Location() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Name() { }

	[CompilerGenerated]
	public ListData<SettlementAddressData> get_OwnedSettlements() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_PrivateId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanRankDescription> get_Rank() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_Sector() { }

	[CompilerGenerated]
	public IPrimitiveData<SettlementDescription> get_Settlement() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_TransactionCoinsNumber() { }

}

