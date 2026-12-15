namespace Game.Realm.BuySettlement;

public class BuySettlementDialogModel : ScreenModel
{
	[CompilerGenerated]
	private Settlement <Settlement>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Dictionary<TierDescription, Dictionary`2<String, Int32>> <ItemAmountsForSettlementPrice>k__BackingField; //Field offset: 0x20

	public Dictionary<TierDescription, Dictionary`2<String, Int32>> ItemAmountsForSettlementPrice
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private Settlement Settlement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BuySettlementDialogModel() { }

	public void CloseDialog() { }

	[CompilerGenerated]
	public Dictionary<TierDescription, Dictionary`2<String, Int32>> get_ItemAmountsForSettlementPrice() { }

	[CompilerGenerated]
	public Settlement get_Settlement() { }

	public void OpenDialog(Settlement settlement) { }

	[CompilerGenerated]
	private void set_Settlement(Settlement value) { }

}

