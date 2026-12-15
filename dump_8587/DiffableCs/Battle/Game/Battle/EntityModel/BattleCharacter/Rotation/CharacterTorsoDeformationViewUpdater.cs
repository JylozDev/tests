namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class CharacterTorsoDeformationViewUpdater : IUpdater
{
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x10
	private readonly CharacterTorsoDeformationView _torsoDeformationView; //Field offset: 0x18
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x20
	private readonly SkeletonAnimationModel _skeletonAnimationModel; //Field offset: 0x28
	private readonly BattleStanceModel _battleStanceModel; //Field offset: 0x30
	private Vector3 _deformation; //Field offset: 0x38
	private float _lastLookYaw; //Field offset: 0x44

	public CharacterTorsoDeformationViewUpdater(CharacterRotationModel rotationModel, CharacterTorsoDeformationView torsoDeformationView, CharacterCrouchModel crouch, SkeletonAnimationModel skeletonAnimationModel, BattleStanceModel battleStanceModel) { }

	public override void Update() { }

}

