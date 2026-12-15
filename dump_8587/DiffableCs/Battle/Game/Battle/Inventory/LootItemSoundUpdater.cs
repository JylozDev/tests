namespace Game.Battle.Inventory;

public class LootItemSoundUpdater : IUpdater
{
	private readonly LootItemSoundModel _lootItemSoundModel; //Field offset: 0x10
	private readonly InventoryItemViewDescriptions _itemViewDescriptions; //Field offset: 0x18
	private readonly InventoryItemTypeViewDescriptions _itemTypeViewDescriptions; //Field offset: 0x20
	private readonly BattleUISoundsViewDescription _soundsViewDescription; //Field offset: 0x28
	private readonly GameObject _playerEmitter; //Field offset: 0x30
	private readonly GameObject _uiEmitter; //Field offset: 0x38
	private readonly Event _findRareLoot; //Field offset: 0x40

	public LootItemSoundUpdater(LootItemSoundModel lootItemSoundModel, InventoryItemViewDescriptions itemViewDescriptions, InventoryItemTypeViewDescriptions itemTypeViewDescriptions, BattleUISoundsViewDescription soundsViewDescription, GameObject playerEmitter, GameObject uiEmitter, Event findRareLoot) { }

	private Event GetDropEvent(IReadOnlyList<InventoryItemDescription> dropItems) { }

	private int GetDropSoundPriority(InventoryItemDescription itemDescription) { }

	public override void Update() { }

}

