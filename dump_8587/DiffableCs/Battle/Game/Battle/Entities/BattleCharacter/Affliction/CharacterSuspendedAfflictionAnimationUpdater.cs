namespace Game.Battle.Entities.BattleCharacter.Affliction;

public class CharacterSuspendedAfflictionAnimationUpdater : LODUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly AnimationStateAssistant _assistant; //Field offset: 0x20
	private readonly CharacterReloadingModel _reloading; //Field offset: 0x28

	public CharacterSuspendedAfflictionAnimationUpdater(CharacterAnimationView animationView, CharacterReloadingModel reloading) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

