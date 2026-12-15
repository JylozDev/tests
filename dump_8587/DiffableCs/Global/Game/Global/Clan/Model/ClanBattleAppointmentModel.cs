namespace Game.Global.Clan.Model;

public class ClanBattleAppointmentModel
{
	private readonly ClanBattleAppointmentData _data; //Field offset: 0x10
	private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig; //Field offset: 0x18
	private readonly ClanBattleTierDescription _clanBattleTier; //Field offset: 0x20
	private readonly IPrimitiveData<Int64> _regionTsOffset; //Field offset: 0x28

	public string ClanId
	{
		 get { } //Length: 79
	}

	public string ClanName
	{
		 get { } //Length: 79
	}

	public string ClanTag
	{
		 get { } //Length: 79
	}

	public bool HasAppointment
	{
		 get { } //Length: 86
	}

	public bool IsDefender
	{
		 get { } //Length: 79
	}

	public int PeriodIndex
	{
		 get { } //Length: 79
	}

	public int StartOffsetIndex
	{
		 get { } //Length: 79
	}

	public ClanBattleAppointmentModel(ClanBattleAppointmentData data, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, ClanBattleTierDescription clanBattleTier, IPrimitiveData<Int64> regionTsOffset) { }

	public string get_ClanId() { }

	public string get_ClanName() { }

	public string get_ClanTag() { }

	public bool get_HasAppointment() { }

	public bool get_IsDefender() { }

	public int get_PeriodIndex() { }

	public int get_StartOffsetIndex() { }

	public ClanBattlePhaseTimesConfig GetPhaseTimesConfig() { }

	public long GetPreparePhaseEndTs() { }

	public long GetStartTs() { }

	public bool IsAppointmentWithPreparePhase(long now) { }

}

