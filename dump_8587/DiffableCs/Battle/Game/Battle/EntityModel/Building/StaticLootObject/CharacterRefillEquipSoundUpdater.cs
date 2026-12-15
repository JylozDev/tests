namespace Game.Battle.EntityModel.Building.StaticLootObject;

public class CharacterRefillEquipSoundUpdater : LODUpdater
{
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x18
	private readonly Event _refillEquipEvent; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public CharacterRefillEquipSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, IRegisterDisposable registerDisposable, Event refillEquipEvent, GameObject soundEmitter) { }

	private void Dispose() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

