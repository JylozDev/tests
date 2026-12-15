namespace Game.Battle.EntityModel.Player.Rotation;

public class PlayerRotationPitchUpdater : IUpdater
{
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x18
	private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription; //Field offset: 0x20

	public PlayerRotationPitchUpdater(PlayerRotationInputModel playerRotationInput, CharacterRotationModel rotationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription) { }

	public override void Update() { }

}

