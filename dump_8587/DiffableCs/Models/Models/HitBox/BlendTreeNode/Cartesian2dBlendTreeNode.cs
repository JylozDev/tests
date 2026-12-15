namespace Models.HitBox.BlendTreeNode;

public class Cartesian2dBlendTreeNode : IBlendTreeNode
{
	[CompilerGenerated]
	private readonly IBlendTreeNode[] <Nodes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Single[] <Points>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Arg0>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <Arg0MinValue>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Arg0MaxValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <Arg1>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <Arg1MinValue>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <Arg1MaxValue>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly Single[] <OffsetsData>k__BackingField; //Field offset: 0x38

	public int Arg0
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float Arg0MaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Arg0MinValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int Arg1
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float Arg1MaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Arg1MinValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public IBlendTreeNode[] Nodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Single[] OffsetsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Single[] Points
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Cartesian2dBlendTreeNode(IBlendTreeNode[] nodes, Single[] points, int arg0, float arg0MinValue, float arg0MaxValue, int arg1, float arg1MinValue, float arg1MaxValue, Single[] offsetsData) { }

	private void CalculateWeightsForPoint(float px, float py, Span<Single> result) { }

	public override void CollectAnimationClips(ReadOnlySpan<Single> args, float nodeWeight, List<ValueTuple`2<AnimationClip, Single>> result) { }

	[CompilerGenerated]
	public int get_Arg0() { }

	[CompilerGenerated]
	public float get_Arg0MaxValue() { }

	[CompilerGenerated]
	public float get_Arg0MinValue() { }

	[CompilerGenerated]
	public int get_Arg1() { }

	[CompilerGenerated]
	public float get_Arg1MaxValue() { }

	[CompilerGenerated]
	public float get_Arg1MinValue() { }

	[CompilerGenerated]
	public IBlendTreeNode[] get_Nodes() { }

	[CompilerGenerated]
	public Single[] get_OffsetsData() { }

	[CompilerGenerated]
	public Single[] get_Points() { }

}

