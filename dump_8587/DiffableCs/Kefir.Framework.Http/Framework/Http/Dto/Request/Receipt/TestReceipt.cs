namespace Framework.Http.Dto.Request.Receipt;

[Nullable(0)]
[NullableContext(2)]
public class TestReceipt : IEquatable<TestReceipt>
{
	[CompilerGenerated]
	private readonly string <PaymentId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <ItemId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Quantity>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <PurchaseTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly double <Price>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <Currency>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <OrderId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <TransactionId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <VirtualItemId>k__BackingField; //Field offset: 0x50

	[JsonPropertyName("currency")]
	[JsonRequired]
	[Nullable(1)]
	public string Currency
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[JsonPropertyName("item_id")]
	[JsonRequired]
	[Nullable(1)]
	public string ItemId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	[JsonPropertyName("order_id")]
	public string OrderId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("payment_id")]
	public string PaymentId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("price")]
	[JsonRequired]
	public double Price
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("purchase_time")]
	[JsonRequired]
	public long PurchaseTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonPropertyName("quantity")]
	[JsonRequired]
	public int Quantity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("transaction_id")]
	public string TransactionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("virtual_item_id")]
	public string VirtualItemId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TestReceipt(string PaymentId, string ItemId, int Quantity, long PurchaseTime, double Price, string Currency, string OrderId, string TransactionId, string VirtualItemId) { }

	[CompilerGenerated]
	protected TestReceipt(TestReceipt original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override TestReceipt <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string PaymentId, out string ItemId, out int Quantity, out long PurchaseTime, out double Price, out string Currency, out string OrderId, out string TransactionId, out string VirtualItemId) { }

	[CompilerGenerated]
	public override bool Equals(TestReceipt other) { }

	[CompilerGenerated]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_Currency() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_ItemId() { }

	[CompilerGenerated]
	public string get_OrderId() { }

	[CompilerGenerated]
	public string get_PaymentId() { }

	[CompilerGenerated]
	public double get_Price() { }

	[CompilerGenerated]
	public long get_PurchaseTime() { }

	[CompilerGenerated]
	public int get_Quantity() { }

	[CompilerGenerated]
	public string get_TransactionId() { }

	[CompilerGenerated]
	public string get_VirtualItemId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(TestReceipt left, TestReceipt right) { }

	[CompilerGenerated]
	public static bool op_Inequality(TestReceipt left, TestReceipt right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_Currency(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_ItemId(string value) { }

	[CompilerGenerated]
	public void set_OrderId(string value) { }

	[CompilerGenerated]
	public void set_PaymentId(string value) { }

	[CompilerGenerated]
	public void set_Price(double value) { }

	[CompilerGenerated]
	public void set_PurchaseTime(long value) { }

	[CompilerGenerated]
	public void set_Quantity(int value) { }

	[CompilerGenerated]
	public void set_TransactionId(string value) { }

	[CompilerGenerated]
	public void set_VirtualItemId(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

