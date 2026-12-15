namespace Game.Battle.ShopSplit;

public class TraderSplitInputUpdater : IUpdater
{
	private readonly ShopSplitModel _splitModel; //Field offset: 0x10
	private readonly SliderModel _sliderModel; //Field offset: 0x18
	private int _oldValue; //Field offset: 0x20

	public TraderSplitInputUpdater(ShopSplitModel splitModel, SliderModel sliderModel) { }

	public override void Update() { }

}

