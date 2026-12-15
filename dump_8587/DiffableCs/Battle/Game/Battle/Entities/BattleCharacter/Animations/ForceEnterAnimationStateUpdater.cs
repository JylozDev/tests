namespace Game.Battle.Entities.BattleCharacter.Animations;

public class ForceEnterAnimationStateUpdater : IUpdater
{
	private readonly CharacterAnimationView _view; //Field offset: 0x10
	private readonly BattleCharacterModel _character; //Field offset: 0x18
	private bool _inKnockedOut; //Field offset: 0x20
	private bool _isCrouching; //Field offset: 0x21

	public ForceEnterAnimationStateUpdater(CharacterAnimationView view, BattleCharacterModel character) { }

	public override void Update() { }

}

