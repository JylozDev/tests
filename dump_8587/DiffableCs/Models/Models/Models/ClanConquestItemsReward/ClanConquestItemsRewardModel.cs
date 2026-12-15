namespace Models.Models.ClanConquestItemsReward;

public class ClanConquestItemsRewardModel
{
	private static readonly long _noValue; //Field offset: 0x0
	private readonly IPrimitiveData<Int64> _data; //Field offset: 0x10

	public long CooldownEndTs
	{
		 get { } //Length: 84
	}

	public long CooldownStartTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 143
	}

	private static ClanConquestItemsRewardModel() { }

	public ClanConquestItemsRewardModel(IPrimitiveData<Int64> data) { }

	public void Deactivate() { }

	public long get_CooldownEndTs() { }

	public long get_CooldownStartTs() { }

	public bool get_IsActive() { }

	public void SetCooldownStartTs(long startTs) { }

}

