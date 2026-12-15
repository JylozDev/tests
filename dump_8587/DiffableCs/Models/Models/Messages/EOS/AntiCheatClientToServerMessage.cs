namespace Models.Messages.EOS;

public class AntiCheatClientToServerMessage : Message
{
	private readonly IPrimitiveData<Byte[]> _data; //Field offset: 0x20

	public Byte[] Data
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public AntiCheatClientToServerMessage(Byte[] data) { }

	public AntiCheatClientToServerMessage() { }

	public Byte[] get_Data() { }

	public virtual string get_Type() { }

}

