namespace Models.Messages;

public class CheatTeleportMessage : Message
{
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _z; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _lx; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _ly; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _lz; //Field offset: 0x48

	public float Lx
	{
		 get { } //Length: 70
	}

	public float Ly
	{
		 get { } //Length: 70
	}

	public float Lz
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

	public CheatTeleportMessage(float x, float y, float z, float lx, float ly, float lz) { }

	public CheatTeleportMessage() { }

	public float get_Lx() { }

	public float get_Ly() { }

	public float get_Lz() { }

	public virtual string get_Type() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

}

