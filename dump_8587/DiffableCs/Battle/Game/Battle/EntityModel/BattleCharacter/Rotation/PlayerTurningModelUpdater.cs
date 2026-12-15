namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class PlayerTurningModelUpdater : IUpdater
{
	private const float _eps = 0,001; //Field offset: 0x0
	private readonly CharacterRotationModel _rotationModel; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly PlayerTurningModel _turningModel; //Field offset: 0x20
	private readonly BattleStanceModel _battleStanceModel; //Field offset: 0x28
	private readonly CharacterVelocityModel _velocityModel; //Field offset: 0x30
	private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40

	public PlayerTurningModelUpdater(CharacterRotationModel rotationModel, IBattleCharacterStateModel stateModel, PlayerTurningModel turningModel, BattleStanceModel battleStanceModel, CharacterVelocityModel velocityModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, INow now) { }

	public override void Update() { }

}

