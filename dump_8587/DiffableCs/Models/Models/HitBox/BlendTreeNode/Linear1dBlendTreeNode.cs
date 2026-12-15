namespace Models.HitBox.BlendTreeNode;

public class Linear1dBlendTreeNode : IBlendTreeNode
{
	[CompilerGenerated]
	private readonly IBlendTreeNode[] <Nodes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Single[] <Weights>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Arg0>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <Arg0MinValue>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Arg0MaxValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Single[] <IntervalInvLengths>k__BackingField; //Field offset: 0x30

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

	public Single[] IntervalInvLengths
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IBlendTreeNode[] Nodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Single[] Weights
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Linear1dBlendTreeNode(IBlendTreeNode[] nodes, Single[] weights, int arg0, float arg0MinValue, float arg0MaxValue, Single[] intervalInvLengths) { }

	public override void CollectAnimationClips(ReadOnlySpan<Single> args, float nodeWeight, List<ValueTuple`2<AnimationClip, Single>> result) { }

	[CompilerGenerated]
	public int get_Arg0() { }

	[CompilerGenerated]
	public float get_Arg0MaxValue() { }

	[CompilerGenerated]
	public float get_Arg0MinValue() { }

	[CompilerGenerated]
	public Single[] get_IntervalInvLengths() { }

	[CompilerGenerated]
	public IBlendTreeNode[] get_Nodes() { }

	[CompilerGenerated]
	public Single[] get_Weights() { }

}

