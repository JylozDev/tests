namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterGetUpAfterGetRevivedAnimationUpdater : IUpdater
{
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private readonly CharacterAnimationView _view; //Field offset: 0x18
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private Nullable<Single> _progress; //Field offset: 0x30

	public CharacterGetUpAfterGetRevivedAnimationUpdater(IBattleCharacterStateModel stateModel, CharacterAnimationView view, KnockoutModel knockoutModel, INow now) { }

	public override void Update() { }

}

