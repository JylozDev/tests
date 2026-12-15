namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterArrestAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public CharacterArrestAnimationUpdater(CharacterAnimationView animationView, ProlongedInteractionModel prolongedInteractionModel, INow now) { }

	public override void Update() { }

}

