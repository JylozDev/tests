namespace Game.Battle.EntityModel.Building.StaticLootObject;

public class CharacterSetOrRemoveDrillSoundUpdater : LODUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly SafeDoorViewDescription _safeDoorViewDescription; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private bool _isSetInProcess; //Field offset: 0x30
	private bool _isRemoveInProcess; //Field offset: 0x31

	public CharacterSetOrRemoveDrillSoundUpdater(BattleCharacterModel serverModel, SafeDoorViewDescription safeDoorViewDescription, GameObject soundEmitter, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

