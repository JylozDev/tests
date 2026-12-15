namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryRequest : ISentryJsonSerializable
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> <InternalEnv>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> <InternalOther>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RedactedHeaders <InternalHeaders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Url>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Method>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <ApiTarget>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private object <Data>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <QueryString>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <Cookies>k__BackingField; //Field offset: 0x50

	public string ApiTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Cookies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public object Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public IDictionary<String, String> Env
	{
		[NullableContext(1)]
		 get { } //Length: 123
	}

	[Nullable(1)]
	public IDictionary<String, String> Headers
	{
		[NullableContext(1)]
		 get { } //Length: 106
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<String, String> InternalEnv
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal RedactedHeaders InternalHeaders
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<String, String> InternalOther
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Method
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public IDictionary<String, String> Other
	{
		[NullableContext(1)]
		 get { } //Length: 123
	}

	public string QueryString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SentryRequest() { }

	internal void AddHeaders(IEnumerable<KeyValuePair`2<String, IEnumerable`1<String>>> headers) { }

	[NullableContext(1)]
	public SentryRequest Clone() { }

	internal void CopyTo(SentryRequest request) { }

	[NullableContext(1)]
	public static SentryRequest FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_ApiTarget() { }

	[CompilerGenerated]
	public string get_Cookies() { }

	[CompilerGenerated]
	public object get_Data() { }

	[NullableContext(1)]
	public IDictionary<String, String> get_Env() { }

	[NullableContext(1)]
	public IDictionary<String, String> get_Headers() { }

	[CompilerGenerated]
	internal Dictionary<String, String> get_InternalEnv() { }

	[CompilerGenerated]
	internal RedactedHeaders get_InternalHeaders() { }

	[CompilerGenerated]
	internal Dictionary<String, String> get_InternalOther() { }

	[CompilerGenerated]
	public string get_Method() { }

	[NullableContext(1)]
	public IDictionary<String, String> get_Other() { }

	[CompilerGenerated]
	public string get_QueryString() { }

	[CompilerGenerated]
	public string get_Url() { }

	[CompilerGenerated]
	public void set_ApiTarget(string value) { }

	[CompilerGenerated]
	public void set_Cookies(string value) { }

	[CompilerGenerated]
	public void set_Data(object value) { }

	[CompilerGenerated]
	private void set_InternalEnv(Dictionary<String, String> value) { }

	[CompilerGenerated]
	private void set_InternalHeaders(RedactedHeaders value) { }

	[CompilerGenerated]
	private void set_InternalOther(Dictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_Method(string value) { }

	[CompilerGenerated]
	public void set_QueryString(string value) { }

	[CompilerGenerated]
	public void set_Url(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

