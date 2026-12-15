namespace Game.Battle.Inventory.ConsumableItem;

public class ConsumableItemSoundUpdater : IUpdater
{
	private readonly ConsumableItemSoundModel _soundModel; //Field offset: 0x10
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20

	public ConsumableItemSoundUpdater(ConsumableItemSoundModel soundModel, InventoryItemViewDescriptions inventoryItemViewDescriptions, GameObject soundEmitter) { }

	public override void Update() { }

}

