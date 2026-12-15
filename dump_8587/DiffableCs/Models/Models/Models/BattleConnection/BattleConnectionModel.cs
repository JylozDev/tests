namespace Models.Models.BattleConnection;

public class BattleConnectionModel
{
	private const int _defaultEntityId = -1; //Field offset: 0x0
	private readonly IPrimitiveData<Byte[]> _sessionGuid; //Field offset: 0x10
	private readonly IPrimitiveData<String> _host; //Field offset: 0x18
	private readonly IPrimitiveData<Int32> _port; //Field offset: 0x20
	private readonly IPrimitiveData<String> _token; //Field offset: 0x28
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x30

	public int EntityId
	{
		 get { } //Length: 70
		 set { } //Length: 87
	}

	public bool HasEntityId
	{
		 get { } //Length: 77
	}

	public string Host
	{
		 get { } //Length: 70
	}

	public int Port
	{
		 get { } //Length: 70
	}

	public Byte[] SessionGuid
	{
		 get { } //Length: 181
	}

	public string Token
	{
		 get { } //Length: 70
	}

	public BattleConnectionModel(BattleConnectionData data) { }

	public int get_EntityId() { }

	public bool get_HasEntityId() { }

	public string get_Host() { }

	public int get_Port() { }

	public Byte[] get_SessionGuid() { }

	public string get_Token() { }

	public void set_EntityId(int value) { }

	public void SetConnectionParams(Byte[] sessionGuid, string host, int port, string token) { }

	public void Unset() { }

}

