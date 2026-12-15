namespace Models.Models.ClanBattleJoinCooldown;

public class ClanBattleJoinCooldownModel
{
	private readonly IPrimitiveData<Int64> _data; //Field offset: 0x10

	private long EndTs
	{
		private get { } //Length: 70
	}

	public ClanBattleJoinCooldownModel(IPrimitiveData<Int64> data) { }

	private long get_EndTs() { }

	public bool IsActive(long now) { }

	public void Set(long ts) { }

}

