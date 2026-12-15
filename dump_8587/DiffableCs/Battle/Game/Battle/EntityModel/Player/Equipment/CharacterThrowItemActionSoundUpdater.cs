namespace Game.Battle.EntityModel.Player.Equipment;

public class CharacterThrowItemActionSoundUpdater : LODUpdater
{
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly Event _soundEvent; //Field offset: 0x20
	private readonly ThrowItemViewModel _throwItemViewModel; //Field offset: 0x28
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x30
	private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions; //Field offset: 0x38
	private int _minSoundEvent; //Field offset: 0x40
	private bool _isInCast; //Field offset: 0x44
	private ThrowableItemDescription _throwableItem; //Field offset: 0x48

	public CharacterThrowItemActionSoundUpdater(ItemActionProcessModel itemActionProcessModel, ThrowableItemViewDescriptions throwableItemViewDescriptions, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, ThrowItemViewModel throwItemViewModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void PlaySound() { }

	private void StopSound() { }

}

