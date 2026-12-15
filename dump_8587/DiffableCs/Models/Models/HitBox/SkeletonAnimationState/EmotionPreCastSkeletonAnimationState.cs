namespace Models.HitBox.SkeletonAnimationState;

public class EmotionPreCastSkeletonAnimationState : ISkeletonAnimationState
{
	private readonly BlendTreeDescription _blendTree; //Field offset: 0x10

	public EmotionPreCastSkeletonAnimationState() { }

	public override void Calculate(SkeletonAnimationModel skeletonAnimationModel, out BlendTreeDescription blendTree) { }

}

