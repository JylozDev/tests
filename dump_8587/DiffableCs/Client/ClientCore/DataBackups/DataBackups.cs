namespace ClientCore.DataBackups;

[DefaultMember("Item")]
public class DataBackups : IDataBackups
{
	private readonly Dictionary<Int64, IMemoryOwner`1<Byte>> _backups; //Field offset: 0x10
	private readonly LinkedList<Int64> _ticks; //Field offset: 0x18
	private readonly Dictionary<IMemoryOwner`1<Byte>, Int32> _backupsCounters; //Field offset: 0x20
	private readonly IWriteBinarySerializer _writeSerializer; //Field offset: 0x28
	private readonly IPooledBinaryWriteStream _writeStream; //Field offset: 0x30

	public override ReadOnlyMemory<Byte> Item
	{
		 get { } //Length: 288
	}

	public DataBackups(IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream) { }

	public override void Add(long tickIndex, IData data) { }

	private void Add(long tickIndex, IMemoryOwner<Byte> backup) { }

	public override void Clear() { }

	public override void CopyLast(long tickIndex) { }

	private IMemoryOwner<Byte> CreateBackup(IData data) { }

	public override ReadOnlyMemory<Byte> get_Item(long tickIndex) { }

	public override void RemoveOld(long oldTickIndex) { }

	public override bool TryGetLast(out long last) { }

	public override bool TryGetOldest(out long tickIndex) { }

}

