namespace Models.Physics.BVHTree.Utils;

[Nullable(0)]
[NullableContext(1)]
public class BVHTreeBuildOutputItem : IEquatable<BVHTreeBuildOutputItem>
{
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Parent>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <Child1>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Child2>k__BackingField; //Field offset: 0x1C

	public int Child1
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Child2
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Parent
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public BVHTreeBuildOutputItem(int Index, int Parent, int Child1, int Child2) { }

	[CompilerGenerated]
	protected BVHTreeBuildOutputItem(BVHTreeBuildOutputItem original) { }

	[CompilerGenerated]
	public override BVHTreeBuildOutputItem <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int Index, out int Parent, out int Child1, out int Child2) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(BVHTreeBuildOutputItem other) { }

	[CompilerGenerated]
	public int get_Child1() { }

	[CompilerGenerated]
	public int get_Child2() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public int get_Parent() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(BVHTreeBuildOutputItem left, BVHTreeBuildOutputItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(BVHTreeBuildOutputItem left, BVHTreeBuildOutputItem right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Child1(int value) { }

	[CompilerGenerated]
	public void set_Child2(int value) { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	[CompilerGenerated]
	public void set_Parent(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

