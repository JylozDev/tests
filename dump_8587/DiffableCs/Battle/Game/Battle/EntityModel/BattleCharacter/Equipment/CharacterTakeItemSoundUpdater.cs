namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class CharacterTakeItemSoundUpdater : LODUpdater
{
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x18
	private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress; //Field offset: 0x20
	private readonly BattleScreenContent _content; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly BattleCharacterViewDescription _battleCharacterViewDescription; //Field offset: 0x38
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x40
	private InventoryItemDescription _oldItem; //Field offset: 0x48
	private long _quickSlotSelectProgressEndTs; //Field offset: 0x50

	public CharacterTakeItemSoundUpdater(SelectedItemModel selectedItemModel, QuickSlotSelectProgressModel quickSlotSelectProgress, BattleScreenContent content, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, IBattleCharacterStateModel stateModel) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void PlaySound(Event sound, InventoryItemDescription item) { }

}

