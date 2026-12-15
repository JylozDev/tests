namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterMoveSpeedAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly BattleCharacterConfig _config; //Field offset: 0x20
	private readonly BattleCharacterViewDescription _viewDescription; //Field offset: 0x28
	private bool _isInKnockout; //Field offset: 0x30

	public CharacterMoveSpeedAnimationUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel stateModel, BattleCharacterConfig config, BattleCharacterViewDescription viewDescription) { }

	private float CalculateKnockoutSpeedModifier() { }

	private bool IsKnockOut() { }

	public override void Update() { }

}

