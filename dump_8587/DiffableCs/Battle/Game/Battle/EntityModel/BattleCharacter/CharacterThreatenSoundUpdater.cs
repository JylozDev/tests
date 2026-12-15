namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterThreatenSoundUpdater : LODUpdater
{
	private readonly IPrimitiveModel<Int64> _threatenTs; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x30
	private long _lastTs; //Field offset: 0x38

	public CharacterThreatenSoundUpdater(IPrimitiveModel<Int64> threatenTs, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

