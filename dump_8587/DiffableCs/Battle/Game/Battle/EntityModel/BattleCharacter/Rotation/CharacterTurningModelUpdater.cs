namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class CharacterTurningModelUpdater : IUpdater
{
	private readonly TurningModel _turningModel; //Field offset: 0x10
	private readonly CharacterTurningModel _characterTurningModel; //Field offset: 0x18
	private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28

	public CharacterTurningModelUpdater(TurningModel turningModel, CharacterTurningModel characterTurningModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, INow now) { }

	public override void Update() { }

}

