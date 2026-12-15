namespace ClientCore.SteamOps.Responses;

public class StoreInfoResponse : IEquatable<StoreInfoResponse>
{
	[CompilerGenerated]
	private readonly StoreUserInfo <User>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly String[] <TransactionTiers>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[JsonPropertyName("transaction_tiers")]
	[JsonRequired]
	public String[] TransactionTiers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("user")]
	[JsonRequired]
	public StoreUserInfo User
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public StoreInfoResponse(StoreUserInfo User, String[] TransactionTiers) { }

	[CompilerGenerated]
	protected StoreInfoResponse(StoreInfoResponse original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override StoreInfoResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out StoreUserInfo User, out String[] TransactionTiers) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(StoreInfoResponse other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public String[] get_TransactionTiers() { }

	[CompilerGenerated]
	public StoreUserInfo get_User() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(StoreInfoResponse left, StoreInfoResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(StoreInfoResponse left, StoreInfoResponse right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_TransactionTiers(String[] value) { }

	[CompilerGenerated]
	public void set_User(StoreUserInfo value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

