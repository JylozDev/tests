namespace Game.Battle.ShopSplit;

public class TraderSplitDescriptionTextUpdater : IUpdater
{
	private readonly Text<Int32, Money, Boolean> _description; //Field offset: 0x10
	private readonly Text<Money, String> _buttonBuy; //Field offset: 0x18
	private readonly ShopSplitModel _shopSplitModel; //Field offset: 0x20
	private readonly DirtyCashModel _laptopDirtyCashModel; //Field offset: 0x28
	private int _currentCost; //Field offset: 0x30
	private int _currentCount; //Field offset: 0x34
	private readonly string _enoughMoneyColor; //Field offset: 0x38
	private readonly string _notEnoughMoneyColor; //Field offset: 0x40

	public TraderSplitDescriptionTextUpdater(Text<Money, String> buttonBuy, ShopSplitModel shopSplitModel, DirtyCashModel laptopDirtyCashModel, PaletteColor enoughMoneyPaletteColor, PaletteColor notEnoughMoneyPaletteColor) { }

	public override void Update() { }

}

