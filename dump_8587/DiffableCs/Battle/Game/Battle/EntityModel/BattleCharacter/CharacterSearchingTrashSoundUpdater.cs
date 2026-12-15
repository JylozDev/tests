namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterSearchingTrashSoundUpdater : LODUpdater
{
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x18
	private readonly IPrimitiveModel<PlayerRoleDescription> _role; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly Event _soundEvent; //Field offset: 0x30
	private readonly Event _finishSoundEvent; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48
	private long _endTs; //Field offset: 0x50

	public CharacterSearchingTrashSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, IPrimitiveModel<PlayerRoleDescription> role, GameObject soundEmitter, Event soundEvent, Event finishSoundEvent, INow now, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSound() { }

}

