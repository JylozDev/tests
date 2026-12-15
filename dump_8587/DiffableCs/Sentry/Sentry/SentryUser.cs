namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryUser : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__25_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__25_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <CopyTo>b__25_0(KeyValuePair<String, String> entry) { }

		[NullableContext(0)]
		internal string <CopyTo>b__25_1(KeyValuePair<String, String> entry) { }

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<SentryUser> <PropertyChanged>k__BackingField; //Field offset: 0x10
	private string _id; //Field offset: 0x18
	private string _username; //Field offset: 0x20
	private string _email; //Field offset: 0x28
	private string _ipAddress; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private IDictionary<String, String> _other; //Field offset: 0x38

	public string Email
	{
		 get { } //Length: 5
		 set { } //Length: 85
	}

	public string Id
	{
		 get { } //Length: 5
		 set { } //Length: 85
	}

	public string IpAddress
	{
		 get { } //Length: 5
		 set { } //Length: 85
	}

	[Nullable(1)]
	public IDictionary<String, String> Other
	{
		[NullableContext(1)]
		 get { } //Length: 123
		[NullableContext(1)]
		 set { } //Length: 66
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal Action<SentryUser> PropertyChanged
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string Username
	{
		 get { } //Length: 5
		 set { } //Length: 85
	}

	public SentryUser() { }

	[NullableContext(1)]
	public SentryUser Clone() { }

	internal void CopyTo(SentryUser user) { }

	[NullableContext(1)]
	public static SentryUser FromJson(JsonElement json) { }

	public string get_Email() { }

	public string get_Id() { }

	public string get_IpAddress() { }

	[NullableContext(1)]
	public IDictionary<String, String> get_Other() { }

	[CompilerGenerated]
	internal Action<SentryUser> get_PropertyChanged() { }

	public string get_Username() { }

	internal bool HasAnyData() { }

	public void set_Email(string value) { }

	public void set_Id(string value) { }

	public void set_IpAddress(string value) { }

	[NullableContext(1)]
	public void set_Other(IDictionary<String, String> value) { }

	[CompilerGenerated]
	internal void set_PropertyChanged(Action<SentryUser> value) { }

	public void set_Username(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

