namespace Game.Battle.EntityModel.Player;

public class CharacterReviveSoundUpdater : LODUpdater
{
	private readonly RevivalModel _revivalModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly Event _soundEvent; //Field offset: 0x30
	private long _lastReviveEndTs; //Field offset: 0x38

	public CharacterReviveSoundUpdater(RevivalModel revivalModel, INow now, GameObject soundEmitter, IRegisterDisposable registerDisposable, Event soundEvent) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void StopSound() { }

}

