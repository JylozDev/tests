namespace Game.Global.Payments;

public class PurchaseModel
{
	[CompilerGenerated]
	private readonly TransactionDescription <Transaction>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <OrderId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <TransactionId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private PurchaseState <State>k__BackingField; //Field offset: 0x28

	public string OrderId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private PurchaseState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TransactionTierDescription Tier
	{
		 get { } //Length: 29
	}

	public TransactionDescription Transaction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string TransactionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PurchaseModel(TransactionDescription transaction, string orderId, string transactionId) { }

	[CompilerGenerated]
	public string get_OrderId() { }

	[CompilerGenerated]
	public PurchaseState get_State() { }

	public TransactionTierDescription get_Tier() { }

	[CompilerGenerated]
	public TransactionDescription get_Transaction() { }

	[CompilerGenerated]
	public string get_TransactionId() { }

	[CompilerGenerated]
	private void set_State(PurchaseState value) { }

	public void SetState(PurchaseState state) { }

}

