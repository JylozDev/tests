namespace Framework.Replication.Serializer.Binary.Diff;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct DiffBinaryContext
{
	public readonly IBinaryWriteStream Stream; //Field offset: 0x0
	public readonly int SinceTick; //Field offset: 0x8

	public DiffBinaryContext(IBinaryWriteStream stream, int sinceTick) { }

}

