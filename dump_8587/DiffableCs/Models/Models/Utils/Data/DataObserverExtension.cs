namespace Models.Utils.Data;

[Extension]
public static class DataObserverExtension
{
	private static readonly IPooledBinaryWriteStream _writeStream; //Field offset: 0x0

	private static DataObserverExtension() { }

	[Extension]
	public static bool Diff(IDiffBinarySerializer serializer, IDataObserver observer, IBinaryWriteStream stream, IReplicationClock replicationClock) { }

	[Extension]
	public static bool IsChanged(IDataObserver dataObserver, int sinceTick) { }

	[Extension]
	public static bool IsChanged(IDataObserver dataObserver, IReplicationClock replicationClock) { }

	[Extension]
	public static Byte[] ToBytes(IDiffBinarySerializer serializer, IDataObserver observer, IReplicationClock replicationClock) { }

}

