namespace Network.Connections;

public interface IRoomConnections
{

	public IRoomConnection Battle
	{
		 get { } //Length: 0
	}

	public IRoomConnection RegionUser
	{
		 get { } //Length: 0
	}

	public IRoomConnection User
	{
		 get { } //Length: 0
	}

	public IRoomConnection get_Battle() { }

	public IRoomConnection get_RegionUser() { }

	public IRoomConnection get_User() { }

}

