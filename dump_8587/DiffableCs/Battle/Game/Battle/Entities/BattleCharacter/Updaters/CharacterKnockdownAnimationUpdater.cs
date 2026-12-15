namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterKnockdownAnimationUpdater : IUpdater
{
	private const float _emptyProgressValue = -1; //Field offset: 0x0
	private readonly CharacterAnimationView _view; //Field offset: 0x10
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private bool _isKnocked; //Field offset: 0x30

	public CharacterKnockdownAnimationUpdater(CharacterAnimationView view, KnockdownModel knockdownModel, IBattleCharacterStateModel stateModel, INow now) { }

	public override void Update() { }

}

