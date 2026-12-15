namespace ClientCore.SteamOps.Responses;

public class StoreUserInfo : IEquatable<StoreUserInfo>
{
	[CompilerGenerated]
	private readonly string <State>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Country>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Currency>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Status>k__BackingField; //Field offset: 0x28

	[JsonPropertyName("country")]
	[JsonRequired]
	public string Country
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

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
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[JsonPropertyName("state")]
	[JsonRequired]
	public string State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("status")]
	[JsonRequired]
	public string Status
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public StoreUserInfo(string State, string Country, string Currency, string Status) { }

	[CompilerGenerated]
	protected StoreUserInfo(StoreUserInfo original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override StoreUserInfo <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string State, out string Country, out string Currency, out string Status) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(StoreUserInfo other) { }

	[CompilerGenerated]
	public string get_Country() { }

	[CompilerGenerated]
	public string get_Currency() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_State() { }

	[CompilerGenerated]
	public string get_Status() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(StoreUserInfo left, StoreUserInfo right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(StoreUserInfo left, StoreUserInfo right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Country(string value) { }

	[CompilerGenerated]
	public void set_Currency(string value) { }

	[CompilerGenerated]
	public void set_State(string value) { }

	[CompilerGenerated]
	public void set_Status(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

