namespace ClientCore.SteamOps.Responses;

[Nullable(0)]
[NullableContext(1)]
public class OrderResponse : IEquatable<OrderResponse>
{
	[CompilerGenerated]
	private readonly long <OrderId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <TransactionId>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("order_id")]
	[JsonRequired]
	public long OrderId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonPropertyName("transaction_id")]
	[JsonRequired]
	public long TransactionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public OrderResponse(long OrderId, long TransactionId) { }

	[CompilerGenerated]
	protected OrderResponse(OrderResponse original) { }

	[CompilerGenerated]
	public override OrderResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out long OrderId, out long TransactionId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(OrderResponse other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public long get_OrderId() { }

	[CompilerGenerated]
	public long get_TransactionId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(OrderResponse left, OrderResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(OrderResponse left, OrderResponse right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_OrderId(long value) { }

	[CompilerGenerated]
	public void set_TransactionId(long value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

