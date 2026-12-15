namespace Game.Battle.EntityModel.Player.Equipment;

public class CharacterThrowItemPostcastSoundUpdater : LODUpdater
{
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x20
	private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions; //Field offset: 0x28
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x30
	private bool _wasPostcast; //Field offset: 0x38
	private ThrowableItemDescription _lastThrowableItem; //Field offset: 0x40

	public CharacterThrowItemPostcastSoundUpdater(GameObject soundEmitter, ItemActionProcessModel itemActionProcessModel, ThrowableItemViewDescriptions throwableItemViewDescriptions, SelectedItemModel selectedItem) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

