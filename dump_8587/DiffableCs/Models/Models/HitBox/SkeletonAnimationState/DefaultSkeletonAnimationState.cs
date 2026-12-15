namespace Models.HitBox.SkeletonAnimationState;

public class DefaultSkeletonAnimationState : ISkeletonAnimationState
{
	private readonly BlendTreeDescription _blendTree; //Field offset: 0x10

	public DefaultSkeletonAnimationState(BlendTreeDescription blendTree) { }

	public override void Calculate(SkeletonAnimationModel skeletonAnimationModel, out BlendTreeDescription blendTree) { }

}

