namespace Models.HitBox.Animation;

public class AnimationBlendTree
{
	[CompilerGenerated]
	private readonly IBlendTreeNode <Node>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BlendTreeMotionTime <MotionTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BlendTreeArg[] <Args>k__BackingField; //Field offset: 0x20

	public BlendTreeArg[] Args
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BlendTreeMotionTime MotionTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IBlendTreeNode Node
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AnimationBlendTree(IBlendTreeNode node, BlendTreeMotionTime motionTime, BlendTreeArg[] args) { }

	[CompilerGenerated]
	public BlendTreeArg[] get_Args() { }

	[CompilerGenerated]
	public BlendTreeMotionTime get_MotionTime() { }

	[CompilerGenerated]
	public IBlendTreeNode get_Node() { }

}

