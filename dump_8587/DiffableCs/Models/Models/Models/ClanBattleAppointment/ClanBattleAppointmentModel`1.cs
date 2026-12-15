namespace Models.Models.ClanBattleAppointment;

public class ClanBattleAppointmentModel
{
	private readonly ClanBattleAppointmentData _data; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <Description>k__BackingField; //Field offset: 0x0

	public ClanEmblemDescription ClanEmblem
	{
		 get { } //Length: 79
	}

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

	public T Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public ClanBattleAppointmentModel`1(T description, ClanBattleAppointmentData data) { }

	public ClanEmblemDescription get_ClanEmblem() { }

	public string get_ClanId() { }

	public string get_ClanName() { }

	public string get_ClanTag() { }

	[CompilerGenerated]
	public T get_Description() { }

	public bool get_HasAppointment() { }

	public bool get_IsDefender() { }

	public int get_PeriodIndex() { }

	public int get_StartOffsetIndex() { }

	public void Set(int periodIndex, bool isDefender, string clanId, string clanName, string clanTag, ClanEmblemDescription clanEmblem, int startOffsetIndex) { }

	public void Unset() { }

}

