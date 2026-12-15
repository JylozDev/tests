namespace Game.Global.Inventory.Reveal.Models;

public class InventoryRevealModel
{
	private readonly int _capacity; //Field offset: 0x10
	internal readonly Queue<Int64> _queue; //Field offset: 0x18
	internal readonly Dictionary<Int64, IRevealContainerModel> _dictionary; //Field offset: 0x20

	public InventoryRevealModel(int capacity) { }

	public IRevealContainerModel CreateRevealModel(Dictionary<Int32, String> snapshot, InventoryRevealIdModel revealIdModel) { }

	public IRevealContainerModel SetOpenedRevealModel(InventoryRevealIdModel revealIdModel) { }

	public bool TryGetRevealModel(InventoryRevealIdModel revealIdModel, out IRevealContainerModel model) { }

}

