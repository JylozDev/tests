namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterHandsUpSoundUpdater : LODUpdater
{
	private readonly SurrenderStateModel _surrenderStateModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38

	public CharacterHandsUpSoundUpdater(SurrenderStateModel surrenderStateModel, GameObject soundEmitter, Event soundEvent, INow now) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool IsActiveSound() { }

}

