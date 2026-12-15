namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PooledBlobBuilder : BlobBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PooledBlobBuilder <.cctor>b__8_0() { }

	}

	private const int PoolSize = 128; //Field offset: 0x0
	private const int ChunkSize = 1024; //Field offset: 0x0
	private static readonly ObjectPool<PooledBlobBuilder> s_chunkPool; //Field offset: 0x0

	private static PooledBlobBuilder() { }

	private PooledBlobBuilder(int size) { }

	protected virtual BlobBuilder AllocateChunk(int minimalSize) { }

	public void Free() { }

	protected virtual void FreeChunk() { }

	public static PooledBlobBuilder GetInstance() { }

}

