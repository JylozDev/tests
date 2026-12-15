namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterUnlockingAnimationUpdater : LODUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public CharacterUnlockingAnimationUpdater(CharacterAnimationView animationView, BattleCharacterModel character, BattleModel battleModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool IsActive() { }

	private void UpdateByActive(bool isActive) { }

}

