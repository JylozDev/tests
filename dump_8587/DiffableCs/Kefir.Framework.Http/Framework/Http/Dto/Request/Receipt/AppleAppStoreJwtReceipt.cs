namespace Framework.Http.Dto.Request.Receipt;

[Nullable(0)]
[NullableContext(1)]
public class AppleAppStoreJwtReceipt : IEquatable<AppleAppStoreJwtReceipt>
{
	[CompilerGenerated]
	private readonly string <Payload>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <VirtualItemId>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("payload")]
	[JsonRequired]
	public string Payload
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

	public AppleAppStoreJwtReceipt(string Payload, string VirtualItemId) { }

	[CompilerGenerated]
	protected AppleAppStoreJwtReceipt(AppleAppStoreJwtReceipt original) { }

	[CompilerGenerated]
	public override AppleAppStoreJwtReceipt <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Payload, out string VirtualItemId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(AppleAppStoreJwtReceipt other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Payload() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_VirtualItemId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(AppleAppStoreJwtReceipt left, AppleAppStoreJwtReceipt right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(AppleAppStoreJwtReceipt left, AppleAppStoreJwtReceipt right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Payload(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_VirtualItemId(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

