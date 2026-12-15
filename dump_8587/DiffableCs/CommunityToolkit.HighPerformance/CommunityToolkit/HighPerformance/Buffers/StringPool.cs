namespace CommunityToolkit.HighPerformance.Buffers;

[Nullable(0)]
[NullableContext(1)]
public sealed class StringPool
{
	[Nullable(0)]
	private struct FixedSizePriorityMap
	{
		[NullableContext(0)]
		private struct HeapEntry
		{
			public uint Timestamp; //Field offset: 0x0
			public int MapIndex; //Field offset: 0x4

		}

		[NullableContext(0)]
		private struct MapEntry
		{
			public int HashCode; //Field offset: 0x0
			[Nullable(2)]
			public string Value; //Field offset: 0x8
			public int NextIndex; //Field offset: 0x10
			public int HeapIndex; //Field offset: 0x14

		}

		private const int EndOfList = -1; //Field offset: 0x0
		private readonly Int32[] buckets; //Field offset: 0x0
		private readonly MapEntry[] mapEntries; //Field offset: 0x8
		private readonly HeapEntry[] heapEntries; //Field offset: 0x10
		private int count; //Field offset: 0x18
		private uint timestamp; //Field offset: 0x1C

		public object SyncRoot
		{
			[IsReadOnly]
			 get { } //Length: 4
		}

		public FixedSizePriorityMap(int capacity) { }

		public void Add(string value, int hashcode) { }

		[IsReadOnly]
		public object get_SyncRoot() { }

		public string GetOrAdd(string value, int hashcode) { }

		[NullableContext(0)]
		public string GetOrAdd(ReadOnlySpan<Char> span, int hashcode) { }

		private void Insert(string value, int hashcode) { }

		private void Remove(int hashcode, int mapIndex) { }

		public void Reset() { }

		[NullableContext(0)]
		public bool TryGet(ReadOnlySpan<Char> span, int hashcode, out string value) { }

		[NullableContext(0)]
		private string TryGet(ReadOnlySpan<Char> span, int hashcode) { }

		[IsReadOnly]
		private void UpdateAllTimestamps() { }

		private void UpdateTimestamp(ref int heapIndex) { }

	}

	private const int DefaultSize = 2048; //Field offset: 0x0
	private const int MinimumSize = 32; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly StringPool <Shared>k__BackingField; //Field offset: 0x0
	private readonly FixedSizePriorityMap[] maps; //Field offset: 0x10
	private readonly int numberOfMaps; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Size>k__BackingField; //Field offset: 0x1C

	public static StringPool Shared
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public int Size
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	private static StringPool() { }

	public StringPool() { }

	public StringPool(int minimumSize) { }

	[CompilerGenerated]
	internal static void <.ctor>g__FindFactors|5_0(int size, int factor, out uint x, out uint y) { }

	public void Add(string value) { }

	[CompilerGenerated]
	public static StringPool get_Shared() { }

	[CompilerGenerated]
	public int get_Size() { }

	[NullableContext(0)]
	private static int GetHashCode(ReadOnlySpan<Char> span) { }

	public string GetOrAdd(string value) { }

	[NullableContext(0)]
	public string GetOrAdd(ReadOnlySpan<Char> span) { }

	public string GetOrAdd(ReadOnlySpan<Byte> span, Encoding encoding) { }

	public void Reset() { }

	private static void ThrowArgumentOutOfRangeException() { }

	[NullableContext(0)]
	public bool TryGet(ReadOnlySpan<Char> span, out string value) { }

}

