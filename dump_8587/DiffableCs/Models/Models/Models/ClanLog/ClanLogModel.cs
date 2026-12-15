namespace Models.Models.ClanLog;

public class ClanLogModel
{
	private readonly ByteArrayData _data; //Field offset: 0x10

	public bool HasData
	{
		 get { } //Length: 65
	}

	public Byte[] LogData
	{
		 get { } //Length: 61
	}

	public ClanLogModel(ByteArrayData data) { }

	public bool get_HasData() { }

	public Byte[] get_LogData() { }

	public void Set(Byte[] bytes) { }

	public void Unset() { }

}

