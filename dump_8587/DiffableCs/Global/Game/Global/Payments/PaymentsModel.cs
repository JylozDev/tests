namespace Game.Global.Payments;

public class PaymentsModel
{
	[CompilerGenerated]
	private StoreInfoState <StoreInfoStatus>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SteamCurrencyDescription <Currency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <StoreInfoVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<PurchaseModel> <Purchases>k__BackingField; //Field offset: 0x28
	private readonly HashSet<TransactionTierDescription> _availableTiers; //Field offset: 0x30
	private bool _hasStoreInfo; //Field offset: 0x38

	public private SteamCurrencyDescription Currency
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsLoadingStoreInfo
	{
		 get { } //Length: 8
	}

	public List<PurchaseModel> Purchases
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private StoreInfoState StoreInfoStatus
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int StoreInfoVersion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public PaymentsModel() { }

	public bool AvailableTier(TransactionTierDescription transactionTierDescription) { }

	public PurchaseModel FindPurchase(string orderId) { }

	public PurchaseModel FindPurchaseByTransactionId(string transactionId) { }

	[CompilerGenerated]
	public SteamCurrencyDescription get_Currency() { }

	public bool get_IsLoadingStoreInfo() { }

	[CompilerGenerated]
	public List<PurchaseModel> get_Purchases() { }

	[CompilerGenerated]
	public StoreInfoState get_StoreInfoStatus() { }

	[CompilerGenerated]
	public int get_StoreInfoVersion() { }

	[CompilerGenerated]
	private void set_Currency(SteamCurrencyDescription value) { }

	[CompilerGenerated]
	private void set_StoreInfoStatus(StoreInfoState value) { }

	[CompilerGenerated]
	private void set_StoreInfoVersion(int value) { }

	public void StoreInfoApply(SteamCurrencyDescription currency, IList<TransactionTierDescription> availableTiers) { }

	public void StoreInfoFailed() { }

	public void StoreInfoLoading() { }

}

