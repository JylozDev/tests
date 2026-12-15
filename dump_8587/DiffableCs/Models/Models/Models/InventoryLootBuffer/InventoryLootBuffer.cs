namespace Models.Models.InventoryLootBuffer;

public class InventoryLootBuffer
{
	private static readonly Random _random; //Field offset: 0x0
	private readonly Dictionary<InventoryItemDescription, LootInventoryItem> _stackableItems; //Field offset: 0x10
	private readonly List<LootInventoryItem> _allItems; //Field offset: 0x18
	private readonly List<LootInventoryItem> _result; //Field offset: 0x20

	private static InventoryLootBuffer() { }

	public InventoryLootBuffer(int startSize) { }

	public void Add(InventoryItemDescription item, int stackAmount, int ammoOrArmor, int durability, int cumulativePoints) { }

	public List<LootInventoryItem> GetLoot() { }

	public void Reset() { }

	private void Shuffle(List<LootInventoryItem> allItems) { }

}

