namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterKnockoutAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x18
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x20
	private readonly ITransformModel _transformModel; //Field offset: 0x28
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x30
	private bool _isInKnockout; //Field offset: 0x38

	public CharacterKnockoutAnimationUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel state, KnockoutModel knockoutModel, ITransformModel transformModel, ArrestTargetModel arrestTargetModel) { }

	public override void Update() { }

}

