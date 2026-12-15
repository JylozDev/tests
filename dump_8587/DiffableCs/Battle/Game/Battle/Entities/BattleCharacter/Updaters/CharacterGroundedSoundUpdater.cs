namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterGroundedSoundUpdater : LODUpdater
{
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly StateAnimationModel _stateAnimationModel; //Field offset: 0x28
	private readonly List<DistanceEvent> _groundedEvents; //Field offset: 0x30
	private float _fallDistance; //Field offset: 0x38
	private float _startPositionY; //Field offset: 0x3C
	private bool _isActive; //Field offset: 0x40
	private State _state; //Field offset: 0x44

	public CharacterGroundedSoundUpdater(BattleCharacterModel battleCharacterModel, GameObject soundEmitter, StateAnimationModel stateAnimationModel, List<DistanceEvent> groundedEvents) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void PlaySound(float fallDistance) { }

}

