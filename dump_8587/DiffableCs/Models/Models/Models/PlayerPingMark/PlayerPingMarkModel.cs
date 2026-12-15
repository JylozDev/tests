namespace Models.Models.PlayerPingMark;

public class PlayerPingMarkModel
{
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x10
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x18
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x20
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x28
	private readonly IPrimitiveData<PingMarkTypeDescription> _type; //Field offset: 0x30

	public long Ts
	{
		 get { } //Length: 70
	}

	public PingMarkTypeDescription Type
	{
		 get { } //Length: 181
	}

	public float X
	{
		 get { } //Length: 70
	}

	public float Y
	{
		 get { } //Length: 70
	}

	public float Z
	{
		 get { } //Length: 70
	}

	public PlayerPingMarkModel(IPrimitiveData<PingMarkTypeDescription> type, IPrimitiveData<Single> x, IPrimitiveData<Single> y, IPrimitiveData<Single> z, IPrimitiveData<Int64> ts) { }

	public long get_Ts() { }

	public PingMarkTypeDescription get_Type() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

	public void Set(PingMarkTypeDescription type, long ts, float x, float y, float z) { }

}

