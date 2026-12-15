namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl;

public class NeckCharacterHeadManualControlRule : CharacterHeadManualControlRule
{
	private readonly SkeletonAnimationModel _skeletonAnimationModel; //Field offset: 0x10

	public NeckCharacterHeadManualControlRule(SkeletonAnimationModel skeletonAnimationModel) { }

	public virtual void Update(Transform boneTransform, Quaternion constraintRotation, Quaternion lookRotation, float weight) { }

}

