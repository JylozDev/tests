namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterFootstepWhenTurningSoundUpdater : LODUpdater
{
	private readonly FootstepWhenTurningEventView _footstepWhenTurningEventView; //Field offset: 0x18
	private readonly Event _footstepWhenTurningSoundEvent; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28

	public CharacterFootstepWhenTurningSoundUpdater(FootstepWhenTurningEventView footstepWhenTurningEventView, Event footstepWhenTurningSoundEvent, GameObject soundEmitter, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

