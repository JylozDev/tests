namespace Models.Physics.BVHTree.Utils;

[Nullable(0)]
[NullableContext(1)]
public class BVHTreeBuildInputItem : IEquatable<BVHTreeBuildInputItem>
{
	[CompilerGenerated]
	private readonly AABB <AABB>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x28

	public AABB AABB
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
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
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public BVHTreeBuildInputItem(in AABB AABB, int Index) { }

	[CompilerGenerated]
	protected BVHTreeBuildInputItem(BVHTreeBuildInputItem original) { }

	[CompilerGenerated]
	public override BVHTreeBuildInputItem <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out AABB AABB, out int Index) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(BVHTreeBuildInputItem other) { }

	[CompilerGenerated]
	public AABB get_AABB() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(BVHTreeBuildInputItem left, BVHTreeBuildInputItem right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(BVHTreeBuildInputItem left, BVHTreeBuildInputItem right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_AABB(AABB value) { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

