namespace Models.Messages;

public class SetMapMarkMessage : Message
{
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x30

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

	public SetMapMarkMessage(float x, float y, float z) { }

	public SetMapMarkMessage() { }

	public virtual string get_Type() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

}

