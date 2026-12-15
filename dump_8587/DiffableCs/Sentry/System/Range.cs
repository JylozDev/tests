namespace System;

[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal class Range : IEquatable<Range>
{
	[CompilerGenerated]
	private readonly Index <Start>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Index <End>k__BackingField; //Field offset: 0x14

	public static Range All
	{
		 get { } //Length: 82
	}

	public Index End
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public Index Start
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Range(Index Start, Index End) { }

	[CompilerGenerated]
	protected Range(Range original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override Range <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Index Start, out Index End) { }

	public static Range EndAt(Index end) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(Range other) { }

	public static Range get_All() { }

	[CompilerGenerated]
	public Index get_End() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public Index get_Start() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	public ValueTuple<Int32, Int32> GetOffsetAndLength(int length) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(Range left, Range right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(Range left, Range right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_End(Index value) { }

	[CompilerGenerated]
	public void set_Start(Index value) { }

	public static Range StartAt(Index start) { }

	public virtual string ToString() { }

}

