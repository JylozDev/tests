namespace Game.Battle.EntityModel.Player.Rotation;

public class PlayerTurningProgressUpdater : IUpdater
{
	private readonly PlayerTurningModel _playerTurningModel; //Field offset: 0x10
	private readonly CharacterTurningModel _characterTurningModel; //Field offset: 0x18
	private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28

	public PlayerTurningProgressUpdater(PlayerTurningModel playerTurningModel, CharacterTurningModel characterTurningModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, INow now) { }

	public override void Update() { }

}

