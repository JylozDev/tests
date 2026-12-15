namespace Game.Battle.EntityModel.Building.StaticLootObject;

public class CharacterCargoTakeSoundUpdater : LODUpdater
{
	private readonly ProlongedInteractionModel _takeCargoModel; //Field offset: 0x18
	private readonly CharacterCargoModel _characterCargoModel; //Field offset: 0x20
	private readonly Event _takeEvent; //Field offset: 0x28
	private readonly Event _trunkTakeEvent; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private bool _isActive; //Field offset: 0x40
	private bool _hasCargo; //Field offset: 0x41

	public CharacterCargoTakeSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, CharacterCargoModel characterCargoModel, IRegisterDisposable registerDisposable, Event takeEvent, Event trunkTakeEvent, GameObject soundEmitter) { }

	private void Dispose() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

