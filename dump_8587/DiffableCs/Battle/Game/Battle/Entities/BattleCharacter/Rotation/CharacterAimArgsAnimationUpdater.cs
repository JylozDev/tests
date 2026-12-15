namespace Game.Battle.Entities.BattleCharacter.Rotation;

public class CharacterAimArgsAnimationUpdater : IUpdater
{
	private const float _changeSpeed = 5; //Field offset: 0x0
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x10
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x18
	private readonly ArmedModel _armed; //Field offset: 0x20
	private readonly BattleStanceModel _battleStance; //Field offset: 0x28
	private readonly BreakColliderModel _breakCollider; //Field offset: 0x30
	private readonly float _pitchAbsBorder; //Field offset: 0x38
	private readonly float _yawAbsBorder; //Field offset: 0x3C

	public CharacterAimArgsAnimationUpdater(CharacterRotationModel rotationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, ArmedModel armed, BattleStanceModel battleStance, BreakColliderModel breakCollider, CharacterAimingModel aimingModel) { }

	private void CalculatePitch() { }

	private void CalculateYaw() { }

	private void DiscardYaw() { }

	public override void Update() { }

}

