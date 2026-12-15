namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogModel : ScreenModel
{
	[CompilerGenerated]
	private int <EntityId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsBuying>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <IsDailyGraph>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	private int <Amount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <AvailableAmountByLimit>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private int <AvailableAmountByBankAccount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsBuyAvailable>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IsSellAvailable>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private long <NextInfoRequestTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <BuyStartTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <SellStartTs>k__BackingField; //Field offset: 0x40
	public readonly List<Int32> Rates; //Field offset: 0x48
	[CompilerGenerated]
	private float <RatePercentage>k__BackingField; //Field offset: 0x50

	public int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int AvailableAmount
	{
		 get { } //Length: 90
	}

	public int AvailableAmountByBankAccount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int AvailableAmountByLimit
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long BuyStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public private int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsBuyAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsBuying
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsDailyGraph
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsExchangeAvailable
	{
		 get { } //Length: 140
	}

	public bool IsSellAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long NextInfoRequestTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public float RatePercentage
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public long SellStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public CurrencyExchangeDialogModel() { }

	public void Close() { }

	public void ForceNextInfoRequest() { }

	[CompilerGenerated]
	public int get_Amount() { }

	public int get_AvailableAmount() { }

	[CompilerGenerated]
	public int get_AvailableAmountByBankAccount() { }

	[CompilerGenerated]
	public int get_AvailableAmountByLimit() { }

	[CompilerGenerated]
	public long get_BuyStartTs() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public bool get_IsBuyAvailable() { }

	[CompilerGenerated]
	public bool get_IsBuying() { }

	[CompilerGenerated]
	public bool get_IsDailyGraph() { }

	public bool get_IsExchangeAvailable() { }

	[CompilerGenerated]
	public bool get_IsSellAvailable() { }

	[CompilerGenerated]
	public long get_NextInfoRequestTs() { }

	[CompilerGenerated]
	public float get_RatePercentage() { }

	[CompilerGenerated]
	public long get_SellStartTs() { }

	public void Open(int entityId) { }

	[CompilerGenerated]
	public void set_Amount(int value) { }

	[CompilerGenerated]
	public void set_AvailableAmountByBankAccount(int value) { }

	[CompilerGenerated]
	public void set_AvailableAmountByLimit(int value) { }

	[CompilerGenerated]
	public void set_BuyStartTs(long value) { }

	[CompilerGenerated]
	private void set_EntityId(int value) { }

	[CompilerGenerated]
	public void set_IsBuyAvailable(bool value) { }

	[CompilerGenerated]
	public void set_IsBuying(bool value) { }

	[CompilerGenerated]
	public void set_IsDailyGraph(bool value) { }

	[CompilerGenerated]
	public void set_IsSellAvailable(bool value) { }

	[CompilerGenerated]
	public void set_NextInfoRequestTs(long value) { }

	[CompilerGenerated]
	public void set_RatePercentage(float value) { }

	[CompilerGenerated]
	public void set_SellStartTs(long value) { }

}

