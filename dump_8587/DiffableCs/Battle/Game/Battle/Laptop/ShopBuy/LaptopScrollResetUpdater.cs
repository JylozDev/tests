namespace Game.Battle.Laptop.ShopBuy;

public class LaptopScrollResetUpdater : IUpdater
{
	private readonly TabData<Int32> _currentFilter; //Field offset: 0x10
	private readonly TabData<Int32> _currentSubFilter; //Field offset: 0x18
	private readonly TraderShowcaseView _showcaseView; //Field offset: 0x20
	private int _filter; //Field offset: 0x28
	private int _subFilter; //Field offset: 0x2C

	public LaptopScrollResetUpdater(TabData<Int32> currentFilter, TabData<Int32> currentSubFilter, TraderShowcaseView showcaseView) { }

	public override void Update() { }

}

