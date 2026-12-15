namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterProgressLootAnimationUpdater : LODUpdater
{
	private readonly BattleCharacterModel _characterModel; //Field offset: 0x18
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x20
	private readonly CharacterAnimationView _animationView; //Field offset: 0x28
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private long _endTs; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48
	private bool _isBagVisible; //Field offset: 0x49
	private bool _isUnlocking; //Field offset: 0x4A
	private bool _isSearchingTrash; //Field offset: 0x4B

	public CharacterProgressLootAnimationUpdater(BattleCharacterModel characterModel, ProlongedInteractionModel prolongedInteractionModel, CharacterAnimationView animationView, INow now, IBattleEntitiesModel battleEntitiesModel) { }

	private long GetTakeTime() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool IsActive() { }

	private void StopLootingWithBag() { }

	private void StopLootingWithoutBag() { }

	private void UpdateByActive(bool isActive) { }

	private void UpdateLootingWithBag(bool isActive) { }

	private void UpdateLootingWithoutBag(bool isActive) { }

}

