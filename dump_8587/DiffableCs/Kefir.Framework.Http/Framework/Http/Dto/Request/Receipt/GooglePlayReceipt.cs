namespace Framework.Http.Dto.Request.Receipt;

[Nullable(0)]
[NullableContext(1)]
public class GooglePlayReceipt : IEquatable<GooglePlayReceipt>
{
	[CompilerGenerated]
	private readonly string <Json>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Signature>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly double <Price>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Currency>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <VirtualItemId>k__BackingField; //Field offset: 0x30

	[JsonPropertyName("currency")]
	[JsonRequired]
	public string Currency
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("json")]
	[JsonRequired]
	public string Json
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

	[JsonPropertyName("signature")]
	[JsonRequired]
	public string Signature
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("virtual_item_id")]
	[Nullable(2)]
	public string VirtualItemId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public GooglePlayReceipt(string Json, string Signature, double Price, string Currency, string VirtualItemId) { }

	[CompilerGenerated]
	protected GooglePlayReceipt(GooglePlayReceipt original) { }

	[CompilerGenerated]
	public override GooglePlayReceipt <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Json, out string Signature, out double Price, out string Currency, out string VirtualItemId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(GooglePlayReceipt other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_Currency() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Json() { }

	[CompilerGenerated]
	public double get_Price() { }

	[CompilerGenerated]
	public string get_Signature() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_VirtualItemId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(GooglePlayReceipt left, GooglePlayReceipt right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(GooglePlayReceipt left, GooglePlayReceipt right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Currency(string value) { }

	[CompilerGenerated]
	public void set_Json(string value) { }

	[CompilerGenerated]
	public void set_Price(double value) { }

	[CompilerGenerated]
	public void set_Signature(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_VirtualItemId(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

