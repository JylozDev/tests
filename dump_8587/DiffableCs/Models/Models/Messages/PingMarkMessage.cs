namespace Models.Messages;

public class PingMarkMessage : Message
{
	private readonly IPrimitiveData<PingMarkTypeDescription> _type; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x38

	public PingMarkTypeDescription MarkType
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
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

	public PingMarkMessage(PingMarkTypeDescription type, float x, float y, float z) { }

	public PingMarkMessage() { }

	public PingMarkTypeDescription get_MarkType() { }

	public virtual string get_Type() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

}

