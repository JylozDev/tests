namespace Game.Battle.Inventory;

public class ItemSplitInputUpdater : IUpdater
{
	private readonly ItemSplitModel _itemSplitModel; //Field offset: 0x10
	private readonly SliderModel _sliderModel; //Field offset: 0x18
	private int _oldValue; //Field offset: 0x20

	public ItemSplitInputUpdater(ItemSplitModel itemSplitModel, SliderModel sliderModel) { }

	public override void Update() { }

}

