namespace Models.HitBox.BlendTreeNode;

public class AnimationClipBlendTreeNode : IBlendTreeNode
{
	[CompilerGenerated]
	private readonly AnimationClip <AnimationClip>k__BackingField; //Field offset: 0x10

	public AnimationClip AnimationClip
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AnimationClipBlendTreeNode(AnimationClip animationClip) { }

	public override void CollectAnimationClips(ReadOnlySpan<Single> args, float nodeWeight, List<ValueTuple`2<AnimationClip, Single>> result) { }

	[CompilerGenerated]
	public AnimationClip get_AnimationClip() { }

}

