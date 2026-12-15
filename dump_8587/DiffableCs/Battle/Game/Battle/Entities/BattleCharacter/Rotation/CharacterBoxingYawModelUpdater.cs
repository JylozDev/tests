namespace Game.Battle.Entities.BattleCharacter.Rotation;

public class CharacterBoxingYawModelUpdater : IUpdater
{
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x10
	private readonly BattleStanceModel _battleStance; //Field offset: 0x18
	private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription; //Field offset: 0x20

	public CharacterBoxingYawModelUpdater(CharacterRotationModel rotationModel, BattleStanceModel battleStance, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription) { }

	public override void Update() { }

}

