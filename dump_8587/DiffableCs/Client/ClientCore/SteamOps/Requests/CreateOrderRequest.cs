namespace ClientCore.SteamOps.Requests;

public class CreateOrderRequest : IEquatable<CreateOrderRequest>
{
	[CompilerGenerated]
	private readonly string <Uid>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <TransactionTier>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <VirtualItemId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Language>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Currency>k__BackingField; //Field offset: 0x30

	[JsonPropertyName("currency")]
	public string Currency
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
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

	[JsonPropertyName("language")]
	[JsonRequired]
	public string Language
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("transaction_tier")]
	[JsonRequired]
	public string TransactionTier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("uid")]
	[JsonRequired]
	public string Uid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("virtual_item_id")]
	[JsonRequired]
	public string VirtualItemId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CreateOrderRequest(string Uid, string TransactionTier, string VirtualItemId, string Language, string Currency) { }

	[CompilerGenerated]
	protected CreateOrderRequest(CreateOrderRequest original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CreateOrderRequest <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out string TransactionTier, out string VirtualItemId, out string Language, out string Currency) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CreateOrderRequest other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_Currency() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Language() { }

	[CompilerGenerated]
	public string get_TransactionTier() { }

	[CompilerGenerated]
	public string get_Uid() { }

	[CompilerGenerated]
	public string get_VirtualItemId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CreateOrderRequest left, CreateOrderRequest right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CreateOrderRequest left, CreateOrderRequest right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Currency(string value) { }

	[CompilerGenerated]
	public void set_Language(string value) { }

	[CompilerGenerated]
	public void set_TransactionTier(string value) { }

	[CompilerGenerated]
	public void set_Uid(string value) { }

	[CompilerGenerated]
	public void set_VirtualItemId(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

