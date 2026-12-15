namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterDeathAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly CharacterWithWeaponAnimationView _withWeaponAnimationView; //Field offset: 0x18
	private readonly bool _isInstantDead; //Field offset: 0x20
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x28
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x30
	private BattleCharacterState _state; //Field offset: 0x38

	public CharacterDeathAnimationUpdater(BattleCharacterEntityView view, bool isInstantDead, IBattleCharacterStateModel stateModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState) { }

	public override void Update() { }

}

