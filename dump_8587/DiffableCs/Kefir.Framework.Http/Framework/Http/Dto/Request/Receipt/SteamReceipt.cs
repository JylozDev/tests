namespace Framework.Http.Dto.Request.Receipt;

[Nullable(0)]
[NullableContext(2)]
public class SteamReceipt : IEquatable<SteamReceipt>
{
	[CompilerGenerated]
	private readonly uint <ItemId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ulong <OrderId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ulong <TransactionId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <VirtualItemId>k__BackingField; //Field offset: 0x28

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
	public uint ItemId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("order_id")]
	[JsonRequired]
	public ulong OrderId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonPropertyName("transaction_id")]
	[JsonRequired]
	public ulong TransactionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonPropertyName("virtual_item_id")]
	public string VirtualItemId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SteamReceipt(uint ItemId, ulong OrderId, ulong TransactionId, string VirtualItemId) { }

	[CompilerGenerated]
	protected SteamReceipt(SteamReceipt original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override SteamReceipt <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out uint ItemId, out ulong OrderId, out ulong TransactionId, out string VirtualItemId) { }

	[CompilerGenerated]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override bool Equals(SteamReceipt other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public uint get_ItemId() { }

	[CompilerGenerated]
	public ulong get_OrderId() { }

	[CompilerGenerated]
	public ulong get_TransactionId() { }

	[CompilerGenerated]
	public string get_VirtualItemId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(SteamReceipt left, SteamReceipt right) { }

	[CompilerGenerated]
	public static bool op_Inequality(SteamReceipt left, SteamReceipt right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ItemId(uint value) { }

	[CompilerGenerated]
	public void set_OrderId(ulong value) { }

	[CompilerGenerated]
	public void set_TransactionId(ulong value) { }

	[CompilerGenerated]
	public void set_VirtualItemId(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

