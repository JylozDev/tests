namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ArrayShape
{
	[CompilerGenerated]
	private readonly int <Rank>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ImmutableArray<Int32> <Sizes>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ImmutableArray<Int32> <LowerBounds>k__BackingField; //Field offset: 0x10

	public ImmutableArray<Int32> LowerBounds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Rank
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public ImmutableArray<Int32> Sizes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ArrayShape(int rank, ImmutableArray<Int32> sizes, ImmutableArray<Int32> lowerBounds) { }

	[CompilerGenerated]
	public ImmutableArray<Int32> get_LowerBounds() { }

	[CompilerGenerated]
	public int get_Rank() { }

	[CompilerGenerated]
	public ImmutableArray<Int32> get_Sizes() { }

}

