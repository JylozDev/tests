namespace Models.Messages;

public class CheatTeleportSpawnedCarMessage : Message
{
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _ox; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _oy; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _oz; //Field offset: 0x48
	private readonly IPrimitiveData<Single> _ow; //Field offset: 0x50

	public float Ow
	{
		 get { } //Length: 70
	}

	public float Ox
	{
		 get { } //Length: 70
	}

	public float Oy
	{
		 get { } //Length: 70
	}

	public float Oz
	{
		 get { } //Length: 70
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

	public CheatTeleportSpawnedCarMessage(float x, float y, float z, float ox, float oy, float oz, float ow) { }

	public CheatTeleportSpawnedCarMessage() { }

	public float get_Ow() { }

	public float get_Ox() { }

	public float get_Oy() { }

	public float get_Oz() { }

	public virtual string get_Type() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

}

