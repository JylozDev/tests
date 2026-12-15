namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterSelectedItemModelUpdater : IUpdater
{
	private readonly IInventoryItemModel _itemInHands; //Field offset: 0x10
	private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress; //Field offset: 0x18
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x30

	public CharacterSelectedItemModelUpdater(IInventoryItemModel itemInHands, QuickSlotSelectProgressModel quickSlotSelectProgress, SelectedItemModel selectedItem, INow now, IBattleCharacterStateModel stateModel) { }

	private long TakeInTime(InventoryItemDescription itemDescription) { }

	public override void Update() { }

}

