namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl;

public class CharacterHeadManualControlViewUpdater : IUpdater
{
	private readonly SkeletonAnimationModel _skeletonAnimationModel; //Field offset: 0x10
	private readonly CharacterRelativeVelocityModel _relativeVelocityModel; //Field offset: 0x18
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x20
	private readonly CharacterHeadManualControlView _controlView; //Field offset: 0x28
	private float _deformationWeight; //Field offset: 0x30

	public CharacterHeadManualControlViewUpdater(SkeletonAnimationModel skeletonAnimationModel, CharacterRelativeVelocityModel relativeVelocityModel, CharacterRotationModel rotationModel, CharacterHeadManualControlRulesModel characterHeadManualControlRulesModel, CharacterAnimationView characterAnimationView) { }

	public override void Update() { }

}

