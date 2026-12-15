namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterKnockoutAnimationViewUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x18
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x20
	private readonly ITransformModel _transformModel; //Field offset: 0x28
	private bool _isInKnockout; //Field offset: 0x30

	public CharacterKnockoutAnimationViewUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel state, KnockoutModel knockoutModel, ITransformModel transformModel) { }

	private void SetDirection() { }

	public override void Update() { }

}

