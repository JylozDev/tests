namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class CharacterMovementAnimationUpdater : IUpdater
{
	private const float _threshold = 0,001; //Field offset: 0x0
	private readonly IVelocityAnimationView _animationView; //Field offset: 0x10
	private readonly CharacterRelativeVelocityModel _relativeVelocity; //Field offset: 0x18
	private readonly BlendArgs _blendArgs; //Field offset: 0x20
	private readonly ArmedModel _armedModel; //Field offset: 0x28
	private Vector2 _currentVelocity; //Field offset: 0x30
	private Vector2 _smoothDampVelocity; //Field offset: 0x38
	private float _lastVelocityX; //Field offset: 0x40
	private float _lastVelocityY; //Field offset: 0x44
	private float _acceleration; //Field offset: 0x48
	private bool _isArmed; //Field offset: 0x4C

	public CharacterMovementAnimationUpdater(CharacterRelativeVelocityModel relativeVelocity, IVelocityAnimationView animationView, BlendArgs blendArgs, ArmedModel armedModel) { }

	public override void Update() { }

}

