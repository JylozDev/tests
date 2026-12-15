namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl;

public class HeadCharacterHeadManualControlRule : CharacterHeadManualControlRule
{
	private readonly SkeletonAnimationModel _skeletonAnimationModel; //Field offset: 0x10

	public HeadCharacterHeadManualControlRule(SkeletonAnimationModel skeletonAnimationModel) { }

	public virtual void Update(Transform boneTransform, Quaternion constraintRotation, Quaternion lookRotation, float weight) { }

}

