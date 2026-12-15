namespace Game.Battle.Entities.BattleCharacter.Animations;

internal class CharacterChargeCumulativeAnimationUpdater : LODUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x20

	public CharacterChargeCumulativeAnimationUpdater(CharacterAnimationView animationView, ProlongedInteractionModel prolongedInteractionModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

