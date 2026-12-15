namespace Game;

public interface IDevelopGameModel
{

	public BattleModel BattleModel
	{
		 get { } //Length: 0
	}

	public ConnectionState ConnectionState
	{
		 get { } //Length: 0
	}

	public GlobalModel GlobalModel
	{
		 get { } //Length: 0
	}

	public NetworkStatusModel NetworkStatusModel
	{
		 get { } //Length: 0
	}

	public RealmModel RealmModel
	{
		 get { } //Length: 0
	}

	public IData RegionUserData
	{
		 get { } //Length: 0
	}

	public InitedModel RegionUserInitedModel
	{
		 get { } //Length: 0
	}

	public BattleModel get_BattleModel() { }

	public ConnectionState get_ConnectionState() { }

	public GlobalModel get_GlobalModel() { }

	public NetworkStatusModel get_NetworkStatusModel() { }

	public RealmModel get_RealmModel() { }

	public IData get_RegionUserData() { }

	public InitedModel get_RegionUserInitedModel() { }

}

