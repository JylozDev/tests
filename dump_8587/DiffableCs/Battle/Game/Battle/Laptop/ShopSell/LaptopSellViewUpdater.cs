namespace Game.Battle.Laptop.ShopSell;

public class LaptopSellViewUpdater : IUpdater
{
	private readonly GameObject _sellDropAreaView; //Field offset: 0x10
	private readonly InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x18
	private Nullable<Boolean> _isDropActive; //Field offset: 0x20

	public LaptopSellViewUpdater(GameObject sellDropAreaView, InventoryDragAndDropModel dragAndDropModel) { }

	public override void Update() { }

}

