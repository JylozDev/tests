namespace Models.Models.ClanBattleBet;

public class ClanBattleBetModel
{
	private readonly ClanBattleBetData _data; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <Description>k__BackingField; //Field offset: 0x0

	public int Amount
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

	public ClanEmblemDescription Emblem
	{
		 get { } //Length: 79
	}

	public bool IsActive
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

	public ClanBattleBetModel`1(T description, ClanBattleBetData data) { }

	public int get_Amount() { }

	public string get_ClanId() { }

	public string get_ClanName() { }

	public string get_ClanTag() { }

	[CompilerGenerated]
	public T get_Description() { }

	public ClanEmblemDescription get_Emblem() { }

	public bool get_IsActive() { }

	public int get_PeriodIndex() { }

	public int get_StartOffsetIndex() { }

	public void Set(int periodIndex, string clanId, string clanName, string clanTag, ClanEmblemDescription emblem, int startOffsetIndex, int amount) { }

	private void Set(bool isActive, int periodIndex, string clanId, string clanName, string clanTag, ClanEmblemDescription emblem, int startOffsetIndex, int amount) { }

	public void Unset() { }

}

