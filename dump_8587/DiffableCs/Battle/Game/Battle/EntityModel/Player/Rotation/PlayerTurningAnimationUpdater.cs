namespace Game.Battle.EntityModel.Player.Rotation;

public class PlayerTurningAnimationUpdater : IUpdater
{
	private readonly PlayerTurningModel _turningModel; //Field offset: 0x10
	private readonly CharacterTurningModel _characterTurningModel; //Field offset: 0x18
	private readonly CharacterAnimationView _animationView; //Field offset: 0x20
	private long _lastTurnTs; //Field offset: 0x28

	public PlayerTurningAnimationUpdater(PlayerTurningModel turningModel, CharacterTurningModel characterTurningModel, CharacterAnimationView animationView) { }

	public override void Update() { }

}

