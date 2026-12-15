namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterWeaponClickSoundUpdater : LODUpdater
{
	private readonly IPrimitiveModel<Int32> _weaponClickTickIndex; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly Event _soundEvent; //Field offset: 0x38
	private int _lastWeaponClickTickIndex; //Field offset: 0x40

	public CharacterWeaponClickSoundUpdater(IPrimitiveModel<Int32> weaponClickTickIndex, TimeModel time, INow now, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

