namespace Framework.Http.Dto.Request.Receipt;

[Nullable(0)]
[NullableContext(1)]
public class SamsungReceipt : IEquatable<SamsungReceipt>
{
	[CompilerGenerated]
	private readonly string <PurchaseId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <VirtualItemId>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("purchase_id")]
	[JsonRequired]
	public string PurchaseId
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

	public SamsungReceipt(string PurchaseId, string VirtualItemId) { }

	[CompilerGenerated]
	protected SamsungReceipt(SamsungReceipt original) { }

	[CompilerGenerated]
	public override SamsungReceipt <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string PurchaseId, out string VirtualItemId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SamsungReceipt other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_PurchaseId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_VirtualItemId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SamsungReceipt left, SamsungReceipt right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SamsungReceipt left, SamsungReceipt right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_PurchaseId(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_VirtualItemId(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

