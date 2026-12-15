namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class CharacterTurningAnimationUpdater : IUpdater
{
	private readonly TurningModel _turningModel; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly CharacterTurningModel _characterTurningModel; //Field offset: 0x20
	private readonly CharacterAnimationView _animationView; //Field offset: 0x28
	private long _lastTurnTs; //Field offset: 0x30

	public CharacterTurningAnimationUpdater(TurningModel turningModel, IBattleCharacterStateModel stateModel, CharacterTurningModel characterTurningModel, CharacterAnimationView animationView) { }

	public override void Update() { }

}

