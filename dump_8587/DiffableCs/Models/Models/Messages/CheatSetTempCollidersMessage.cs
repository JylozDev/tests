namespace Models.Messages;

public class CheatSetTempCollidersMessage : Message
{
	private readonly IPrimitiveData<Byte[]> _data; //Field offset: 0x20

	public Byte[] Data
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetTempCollidersMessage(Byte[] data) { }

	public CheatSetTempCollidersMessage() { }

	public Byte[] get_Data() { }

	public virtual string get_Type() { }

}

