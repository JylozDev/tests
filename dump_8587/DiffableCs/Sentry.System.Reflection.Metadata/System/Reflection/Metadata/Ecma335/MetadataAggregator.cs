namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal sealed class MetadataAggregator
{
	[NullableContext(0)]
	public struct RowCounts : IComparable<RowCounts>
	{
		public int AggregateInserts; //Field offset: 0x0
		public int Updates; //Field offset: 0x4

		public override int CompareTo(RowCounts other) { }

		[NullableContext(1)]
		public virtual string ToString() { }

	}

	private readonly ImmutableArray<ImmutableArray`1<Int32>> _heapSizes; //Field offset: 0x10
	private readonly ImmutableArray<ImmutableArray`1<RowCounts>> _rowCounts; //Field offset: 0x18

	public MetadataAggregator(MetadataReader baseReader, IReadOnlyList<MetadataReader> deltaReaders) { }

	[NullableContext(2)]
	public MetadataAggregator(IReadOnlyList<Int32> baseTableRowCounts, IReadOnlyList<Int32> baseHeapSizes, IReadOnlyList<MetadataReader> deltaReaders) { }

	private MetadataAggregator(MetadataReader baseReader, IReadOnlyList<Int32> baseTableRowCounts, IReadOnlyList<Int32> baseHeapSizes, IReadOnlyList<MetadataReader> deltaReaders) { }

	internal MetadataAggregator(RowCounts[][] rowCounts, Int32[][] heapSizes) { }

	private static void CalculateBaseCounts(MetadataReader baseReader, out IReadOnlyList<Int32>& baseTableRowCounts, out IReadOnlyList<Int32>& baseHeapSizes) { }

	internal static void CalculateDeltaRowCountsForGeneration(RowCounts[][] rowCounts, int generation, ref EnCMapTableReader encMapTable) { }

	private static ImmutableArray<ImmutableArray`1<Int32>> CalculateHeapSizes(IReadOnlyList<Int32> baseSizes, IReadOnlyList<MetadataReader> deltaReaders) { }

	private static ImmutableArray<ImmutableArray`1<RowCounts>> CalculateRowCounts(IReadOnlyList<Int32> baseRowCounts, IReadOnlyList<MetadataReader> deltaReaders) { }

	internal static RowCounts[][] GetBaseRowCounts(IReadOnlyList<Int32> baseRowCounts, int generations) { }

	public Handle GetGenerationHandle(Handle handle, out int generation) { }

	private static ImmutableArray<ImmutableArray`1<T>> ToImmutable(T[][] array) { }

}

