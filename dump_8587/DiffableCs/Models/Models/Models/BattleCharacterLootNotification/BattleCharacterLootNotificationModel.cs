namespace Models.Models.BattleCharacterLootNotification;

public class BattleCharacterLootNotificationModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount", "IsLost"})]
	private readonly List<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> _items; //Field offset: 0x10

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount", "IsLost"})]
	public IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> Items
	{
		 get { } //Length: 5
	}

	public BattleCharacterLootNotificationModel() { }

	private void Add(InventoryItemDescription item, int amount, bool isLost) { }

	public void Clear() { }

	public IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> get_Items() { }

	public void LootLost(InventoryItemDescription item, int amount) { }

	public void LootReceived(InventoryItemDescription item, int amount) { }

}

