namespace Game.Battle.Entities.BattleCharacter.Rotation;

public class CharacterAimBlendArgsUpdater : IUpdater
{
	private const float _changeSpeed = 5; //Field offset: 0x0
	private readonly BlendArgs _blendArgs; //Field offset: 0x10
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x18
	private readonly ArmedModel _armed; //Field offset: 0x20
	private readonly BattleStanceModel _battleStance; //Field offset: 0x28
	private readonly float _pitchAbsBorder; //Field offset: 0x30
	private readonly float _yawAbsBorder; //Field offset: 0x34

	public CharacterAimBlendArgsUpdater(BlendArgs blendArgs, CharacterRotationModel rotationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, ArmedModel armed, BattleStanceModel battleStance) { }

	private void CalculatePitch() { }

	private void CalculateYaw() { }

	private void DiscardPitch() { }

	private void DiscardYaw() { }

	public override void Update() { }

}

