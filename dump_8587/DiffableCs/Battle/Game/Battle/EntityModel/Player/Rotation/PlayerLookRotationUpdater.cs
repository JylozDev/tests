namespace Game.Battle.EntityModel.Player.Rotation;

public class PlayerLookRotationUpdater : IUpdater
{
	private readonly CharacterRotationModel _rotation; //Field offset: 0x10
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x18
	private readonly BattleStanceModel _battleStance; //Field offset: 0x20
	private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription; //Field offset: 0x28

	public PlayerLookRotationUpdater(CharacterRotationModel rotation, PlayerRotationInputModel rotationInputModel, BattleStanceModel battleStance, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription) { }

	public override void Update() { }

}

