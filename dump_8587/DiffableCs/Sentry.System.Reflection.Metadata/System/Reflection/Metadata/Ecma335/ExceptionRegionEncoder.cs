namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct ExceptionRegionEncoder
{
	private const int TableHeaderSize = 4; //Field offset: 0x0
	private const int SmallRegionSize = 12; //Field offset: 0x0
	private const int FatRegionSize = 24; //Field offset: 0x0
	private const int ThreeBytesMaxValue = 16777215; //Field offset: 0x0
	internal const int MaxSmallExceptionRegions = 20; //Field offset: 0x0
	internal const int MaxExceptionRegions = 699050; //Field offset: 0x0
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <HasSmallFormat>k__BackingField; //Field offset: 0x8

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool HasSmallFormat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal ExceptionRegionEncoder(BlobBuilder builder, bool hasSmallFormat) { }

	public ExceptionRegionEncoder Add(ExceptionRegionKind kind, int tryOffset, int tryLength, int handlerOffset, int handlerLength, EntityHandle catchType = null, int filterOffset = 0) { }

	public ExceptionRegionEncoder AddCatch(int tryOffset, int tryLength, int handlerOffset, int handlerLength, EntityHandle catchType) { }

	public ExceptionRegionEncoder AddFault(int tryOffset, int tryLength, int handlerOffset, int handlerLength) { }

	public ExceptionRegionEncoder AddFilter(int tryOffset, int tryLength, int handlerOffset, int handlerLength, int filterOffset) { }

	public ExceptionRegionEncoder AddFinally(int tryOffset, int tryLength, int handlerOffset, int handlerLength) { }

	internal void AddUnchecked(ExceptionRegionKind kind, int tryOffset, int tryLength, int handlerOffset, int handlerLength, int catchTokenOrOffset) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	[CompilerGenerated]
	public bool get_HasSmallFormat() { }

	internal static int GetExceptionTableSize(int exceptionRegionCount, bool isSmallFormat) { }

	internal static bool IsExceptionRegionCountInBounds(int exceptionRegionCount) { }

	public static bool IsSmallExceptionRegion(int startOffset, int length) { }

	internal static bool IsSmallExceptionRegionFromBounds(int startOffset, int endOffset) { }

	public static bool IsSmallRegionCount(int exceptionRegionCount) { }

	internal static bool IsValidCatchTypeHandle(EntityHandle catchType) { }

	internal static ExceptionRegionEncoder SerializeTableHeader(BlobBuilder builder, int exceptionRegionCount, bool hasSmallRegions) { }

}

