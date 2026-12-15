namespace Game.Global.Clan.Model;

public class ClanLogModel
{
	private readonly ByteArrayData _data; //Field offset: 0x10
	private readonly ClanLogSerializer _serializer; //Field offset: 0x18
	private Byte[] _cachedLogData; //Field offset: 0x20
	private ClanLogValue _cachedLogValue; //Field offset: 0x28

	public Byte[] LogData
	{
		 get { } //Length: 61
	}

	public ClanLogModel(ByteArrayData data, ClanLogSerializer serializer) { }

	public Byte[] get_LogData() { }

	public bool TryGet(out ClanLogValue result) { }

}

