namespace Models.HitBox.SkeletonAnimationState;

public class SexSkeletonAnimationState : ISkeletonAnimationState
{
	private readonly Dictionary<CharacterSexDescription, ISkeletonAnimationState> _states; //Field offset: 0x10

	public SexSkeletonAnimationState(Dictionary<CharacterSexDescription, ISkeletonAnimationState> states) { }

	public override void Calculate(SkeletonAnimationModel skeletonAnimationModel, out BlendTreeDescription blendTree) { }

}

