namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterRevivalAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x18

	public CharacterRevivalAnimationUpdater(CharacterAnimationView animationView, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void Update() { }

}

