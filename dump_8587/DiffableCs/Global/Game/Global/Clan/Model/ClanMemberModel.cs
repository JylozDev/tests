namespace Game.Global.Clan.Model;

public class ClanMemberModel
{
	private readonly ClanMemberData _data; //Field offset: 0x10
	private readonly IPrimitiveData<ClanMemberSlotDescription> _dataLeaderSlot; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ClanMemberSlotDescription <Slot>k__BackingField; //Field offset: 0x20

	public bool IsClanBattle
	{
		 get { } //Length: 200
	}

	public bool IsExist
	{
		 get { } //Length: 86
	}

	public bool IsLeader
	{
		 get { } //Length: 199
	}

	public bool IsOnline
	{
		 get { } //Length: 79
	}

	public long LastOnlineTs
	{
		 get { } //Length: 79
	}

	public LocationDescription Location
	{
		 get { } //Length: 195
	}

	public string Name
	{
		 get { } //Length: 79
	}

	public long PublicId
	{
		 get { } //Length: 79
	}

	public ClanRankDescription Rank
	{
		 get { } //Length: 195
	}

	public SectorDescription Sector
	{
		 get { } //Length: 79
	}

	public SettlementDescription Settlement
	{
		 get { } //Length: 195
	}

	public ClanMemberSlotDescription Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanMemberModel(ClanMemberSlotDescription slot, ClanMemberData data, IPrimitiveData<ClanMemberSlotDescription> dataLeaderSlot) { }

	public bool get_IsClanBattle() { }

	public bool get_IsExist() { }

	public bool get_IsLeader() { }

	public bool get_IsOnline() { }

	public long get_LastOnlineTs() { }

	public LocationDescription get_Location() { }

	public string get_Name() { }

	public long get_PublicId() { }

	public ClanRankDescription get_Rank() { }

	public SectorDescription get_Sector() { }

	public SettlementDescription get_Settlement() { }

	[CompilerGenerated]
	public ClanMemberSlotDescription get_Slot() { }

	public bool OwnsSettlement(SectorDescription sector, SettlementDescription settlement) { }

}

