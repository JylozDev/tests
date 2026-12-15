namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterInterruptArrestingSoundUpdater : LODUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly Event _soundEvent; //Field offset: 0x30
	private readonly IPrimitiveModel<Boolean> _isDeadModel; //Field offset: 0x38
	private bool _isSoundPlaying; //Field offset: 0x40

	public CharacterInterruptArrestingSoundUpdater(ArrestTargetModel arrestTargetModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, IPrimitiveModel<Boolean> isDeadModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSound() { }

}

