namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal sealed class Dsn
{
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Path>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <SecretKey>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <PublicKey>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Uri <ApiBaseUri>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private string <OrgId>k__BackingField; //Field offset: 0x40

	private Uri ApiBaseUri
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	[Nullable(2)]
	public internal string OrgId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 13
	}

	[Nullable(2)]
	public string Path
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public string ProjectId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string PublicKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public string SecretKey
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public string Source
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private Dsn(string source, string projectId, string path, string secretKey, string publicKey, Uri apiBaseUri, string orgId = null) { }

	[CompilerGenerated]
	private Uri get_ApiBaseUri() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_OrgId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Path() { }

	[CompilerGenerated]
	public string get_ProjectId() { }

	[CompilerGenerated]
	public string get_PublicKey() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_SecretKey() { }

	[CompilerGenerated]
	public string get_Source() { }

	public Uri GetEnvelopeEndpointUri() { }

	public Uri GetOtlpTracesEndpointUri() { }

	public Uri GetStoreEndpointUri() { }

	[NullableContext(2)]
	public static bool IsDisabled(string dsn) { }

	public static Dsn Parse(string dsn) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_OrgId(string value) { }

	public virtual string ToString() { }

	[NullableContext(2)]
	public static Dsn TryParse(string dsn) { }

}

