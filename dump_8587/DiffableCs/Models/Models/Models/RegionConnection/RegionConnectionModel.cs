namespace Models.Models.RegionConnection;

public class RegionConnectionModel
{
	private readonly IPrimitiveData<String> _host; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _port; //Field offset: 0x18
	private readonly IPrimitiveData<String> _token; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IData <Data>k__BackingField; //Field offset: 0x28

	public IData Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Host
	{
		 get { } //Length: 70
	}

	public int Port
	{
		 get { } //Length: 70
	}

	public string Token
	{
		 get { } //Length: 70
	}

	public RegionConnectionModel(RegionConnectionData data) { }

	[CompilerGenerated]
	public IData get_Data() { }

	public string get_Host() { }

	public int get_Port() { }

	public string get_Token() { }

	public void Set(string host, int port, string token) { }

	public void Unset() { }

}

